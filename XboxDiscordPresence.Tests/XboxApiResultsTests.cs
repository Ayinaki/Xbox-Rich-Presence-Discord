using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using Xbox_Discord_Presence.Helpers;
using Xbox_Discord_Presence.Models;
using Xunit;

namespace XboxDiscordPresence.Tests
{
    public class XboxApiResultsTests
    {
        /// <summary>
        /// The exact expression PresenceViewModel.LoadData evaluated before the fix, given what
        /// SearchXboxAccountAsync used to return when the request failed.
        /// </summary>
        private static bool PreFixLoadDataGuard(SearchAccount accounts)
        {
            return accounts.Content.ProfileUsers is not null;
        }

        private static Exception TlsFailureLikeTheLog()
        {
            AuthenticationException handshake = new(
                "Authentication failed because the remote party sent a TLS alert: 'ProtocolVersion'.",
                new Win32Exception(unchecked((int)0x80090326)));

            return new HttpRequestException("The SSL connection could not be established, see inner exception.", handshake);
        }

        [Fact]
        public void PreFixGuard_Throws_OnTheObjectAFailedSearchUsedToReturn()
        {
            Assert.Throws<NullReferenceException>(() => PreFixLoadDataGuard(new SearchAccount()));
        }

        [Fact]
        public void FailedSearch_IsReportedAsNoProfile()
        {
            Assert.False(XboxApiResults.TryGetFirstProfile(new SearchAccount(), out ProfileUser profile));
            Assert.Null(profile);
        }

        [Fact]
        public void NullSearchResult_IsReportedAsNoProfile()
        {
            Assert.False(XboxApiResults.TryGetFirstProfile(null, out _));
        }

        public static IEnumerable<object[]> MalformedSearchResponses()
        {
            yield return new object[] { new SearchAccount() };
            yield return new object[] { new SearchAccount { Content = new Content() } };
            yield return new object[] { new SearchAccount { Content = new Content { ProfileUsers = Array.Empty<ProfileUser>() } } };
            yield return new object[] { new SearchAccount { Content = new Content { ProfileUsers = new ProfileUser[] { null } } } };
        }

        [Theory]
        [MemberData(nameof(MalformedSearchResponses))]
        public void AnyMalformedSearchResponse_IsReportedAsNoProfile(SearchAccount accounts)
        {
            Assert.False(XboxApiResults.TryGetFirstProfile(accounts, out ProfileUser profile));
            Assert.Null(profile);
        }

        [Fact]
        public void ValidSearch_ReturnsTheFirstProfile()
        {
            ProfileUser expected = new()
            {
                Id = "2533274812345678",
                Settings = new[] { new Setting { Id = "Gamertag", Value = "M4ST111" } }
            };

            SearchAccount accounts = new() { Content = new Content { ProfileUsers = new[] { expected } } };

            Assert.True(XboxApiResults.TryGetFirstProfile(accounts, out ProfileUser profile));
            Assert.Same(expected, profile);
        }

        [Fact]
        public void FailedPresence_IsReportedAsNoState()
        {
            Assert.False(XboxApiResults.TryGetPresenceState(new Presence(), out string state));
            Assert.Null(state);
        }

        [Fact]
        public void NullPresence_IsReportedAsNoState()
        {
            Assert.False(XboxApiResults.TryGetPresenceState(null, out _));
        }

        [Fact]
        public void ValidPresence_ReturnsItsState()
        {
            Presence presence = new() { Content = new Content { State = "Online" } };

            Assert.True(XboxApiResults.TryGetPresenceState(presence, out string state));
            Assert.Equal("Online", state);
        }

        [Fact]
        public void TlsVersionFailure_PointsAtTheBridgeInsteadOfTheAntivirus()
        {
            string description = XboxApiResults.DescribeFailure(TlsFailureLikeTheLog(), whileSearching: true);

            Assert.Contains("secure (TLS) connection", description);
            Assert.Contains("api.xbl.io", description);
            Assert.Contains("TLS 1.3", description);
            Assert.Contains("Windows 10", description);
            Assert.Contains("local bridge", description);
            Assert.DoesNotContain("   at ", description);
        }

        [Fact]
        public void OtherSecureChannelFailure_StillNamesWhatToTurnOff()
        {
            Exception failure = new HttpRequestException(
                "The SSL connection could not be established, see inner exception.",
                new AuthenticationException("Authentication failed, see inner exception."));

            string description = XboxApiResults.DescribeFailure(failure, whileSearching: true);

            Assert.Contains("secure (TLS) connection", description);
            Assert.Contains("antivirus", description.ToLowerInvariant());
            Assert.Contains("api.xbl.io", description);
            Assert.DoesNotContain("   at ", description);
        }

        [Fact]
        public void Unauthorized_NamesTheKeyAndWhereToReplaceIt()
        {
            HttpRequestException unauthorized = new(
                "Response status code does not indicate success: 401 (Unauthorized).",
                null,
                HttpStatusCode.Unauthorized);

            string description = XboxApiResults.DescribeFailure(unauthorized, whileSearching: true);

            Assert.Contains("API key", description);
            Assert.Contains("401", description);
            Assert.Contains("https://xbl.io", description);
            Assert.Contains("OXBL_API", description);
        }

        [Fact]
        public void NotFound_WhileSearching_MentionsTheGamertag()
        {
            HttpRequestException notFound = new("404", null, HttpStatusCode.NotFound);

            string description = XboxApiResults.DescribeFailure(notFound, whileSearching: true);

            Assert.Contains("Gamertag", description);
        }

        [Fact]
        public void UnexpectedFailure_IsReadableAndCarriesNoStackTrace()
        {
            string description = XboxApiResults.DescribeFailure(new InvalidOperationException("boom"), whileSearching: false);

            Assert.Contains("read your Xbox presence", description);
            Assert.Contains("boom", description);
            Assert.DoesNotContain("   at ", description);
        }
    }
}
