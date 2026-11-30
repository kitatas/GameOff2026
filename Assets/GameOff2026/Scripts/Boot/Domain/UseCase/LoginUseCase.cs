using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameOff2026.Common.Application;
using GameOff2026.Common.Data.Entity;
using GameOff2026.Common.Domain.Repository;

namespace GameOff2026.Boot.Domain.UseCase
{
    public sealed class LoginUseCase
    {
        private readonly UserEntity _userEntity;
        private readonly PlayFabRepository _playFabRepository;
        private readonly SaveRepository _saveRepository;

        public LoginUseCase(UserEntity userEntity, PlayFabRepository playFabRepository, SaveRepository saveRepository)
        {
            _userEntity = userEntity;
            _playFabRepository = playFabRepository;
            _saveRepository = saveRepository;
        }

        public async UniTask InitDummyAsync(CancellationToken token)
        {
            var saveData = await _saveRepository.LoadAsync(token);
            var user = new UserVO(saveData.user, PlayFabUserVO.CreateDummy());
            _userEntity.Set(user);
        }

        public async UniTask<LoginResultVO> LoginAsync(CancellationToken token)
        {
            var user = await FetchUserAsync(token);
            _userEntity.Set(user);
            return new LoginResultVO(true, _userEntity.isRegistered);
        }

        private async UniTask<UserVO> FetchUserAsync(CancellationToken token)
        {
            var saveData = await _saveRepository.LoadAsync(token);
            if (string.IsNullOrEmpty(saveData.user.id))
            {
                return await CreateUserAsync(token);
            }
            else
            {
                var uid = saveData.user.id;
                var playFabUser = await _playFabRepository.LoginAsync(uid, token);
                return new UserVO(saveData.user, playFabUser);
            }
        }

        private async UniTask<UserVO> CreateUserAsync(CancellationToken token)
        {
            for (int i = 0; i < PlayFabConfig.CREATE_UID_RETRY_COUNT; i++)
            {
                var uid = Ulid.NewUlid().ToString();
                var playFabUser = await _playFabRepository.LoginAsync(uid, token);

                if (playFabUser.isNewly)
                {
                    var localUser = new LocalUserVO(uid);
                    _saveRepository.SaveUser(localUser);
                    return new UserVO(localUser, playFabUser);
                }
            }

            throw new RebootExceptionVO(ExceptionConfig.FAILED_TO_CREATE_UID);
        }

        public async UniTask RegisterAsync(UserDisplayNameVO userDisplayName, CancellationToken token)
        {
            var displayName = await _playFabRepository.UpdateDisplayNameAsync(userDisplayName.value, token);
            _userEntity.SetDisplayName(displayName);
        }
    }
}