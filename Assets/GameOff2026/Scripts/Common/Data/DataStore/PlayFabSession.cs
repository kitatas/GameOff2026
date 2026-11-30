using System;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.ProgressionModels;

namespace GameOff2026.Common.Data.DataStore
{
    public sealed class PlayFabSession
    {
        private readonly PlayFabAuthenticationContext _playFabAuthenticationContext;
        private readonly PlayFabProgressionInstanceAPI _playFabProgressionInstanceAPI;

        public PlayFabSession(LoginResult loginResult)
        {
            _playFabAuthenticationContext = new PlayFabAuthenticationContext(
                loginResult.SessionTicket,
                loginResult.EntityToken.EntityToken,
                loginResult.PlayFabId,
                loginResult.EntityToken.Entity.Id,
                loginResult.EntityToken.Entity.Type
            );
            _playFabProgressionInstanceAPI = new PlayFabProgressionInstanceAPI(_playFabAuthenticationContext);
        }

        public string entityType => _playFabAuthenticationContext.EntityType;
        public string entityId => _playFabAuthenticationContext.EntityId;

        public void UpdateStatistics(UpdateStatisticsRequest request,
            Action<UpdateStatisticsResponse> result, Action<PlayFabError> error)
        {
            _playFabProgressionInstanceAPI.UpdateStatistics(request, result, error);
        }

        public void GetLeaderboard(GetEntityLeaderboardRequest request,
            Action<GetEntityLeaderboardResponse> result, Action<PlayFabError> error)
        {
            _playFabProgressionInstanceAPI.GetLeaderboard(request, result, error);
        }
    }
}