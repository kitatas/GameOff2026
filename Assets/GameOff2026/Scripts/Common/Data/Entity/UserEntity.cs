using System;
using System.Collections.Generic;
using System.Linq;
using GameOff2026.Common.Application;

namespace GameOff2026.Common.Data.Entity
{
    public sealed class UserEntity : BaseEntity<UserVO>
    {
        public string displayName => value.playFabUser.displayName.value;
        public bool isRegistered => !string.IsNullOrEmpty(displayName);

        private Dictionary<int, ProgressVO> _achievement;

        private Dictionary<int, ProgressVO> achievement =>
            _achievement ??= (value.playFabUser.progresses ?? Array.Empty<ProgressVO>())
                .ToDictionary(x => x.type, x => x);

        public void SetDisplayName(UserDisplayNameVO userDisplayName)
        {
            var localUser = value.localUser;
            var playFabUser = PlayFabUserVO.UpdateDisplayName(value.playFabUser, userDisplayName);
            var user = new UserVO(localUser, playFabUser);
            Set(user);
        }
    }
}