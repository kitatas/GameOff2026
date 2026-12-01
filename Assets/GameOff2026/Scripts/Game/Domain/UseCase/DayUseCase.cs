using System;
using GameOff2026.Game.Application;
using GameOff2026.Game.Data.Entity;
using R3;

namespace GameOff2026.Game.Domain.UseCase
{
    public sealed class DayUseCase : IDisposable
    {
        private readonly DateEntity _dateEntity;
        private readonly DayEntity _dayEntity;
        private readonly ReactiveProperty<int> _day;
        private readonly ReactiveProperty<bool> _isShift;

        public DayUseCase(DateEntity dateEntity, DayEntity dayEntity)
        {
            _dateEntity = dateEntity;
            _dayEntity = dayEntity;
            _day = new BindableReactiveProperty<int>();
            _isShift = new BindableReactiveProperty<bool>();
        }

        public ReadOnlyReactiveProperty<int> day => _day.ToReadOnlyReactiveProperty();
        public ReadOnlyReactiveProperty<bool> isShift => _isShift.ToReadOnlyReactiveProperty();

        public void Init()
        {
            _dayEntity.Reset();
            _day.Value = _dayEntity.value;
            _isShift.Value = true;
        }

        public void Dawn()
        {
            if (_dateEntity.value is DateType.Day)
            {
                _dayEntity.Increment();
                _day.Value = _dayEntity.value;
            }

            // _isShift.Value = !IsMaxDay();
        }

        public bool IsOverLastDay()
        {
            return _dayEntity.value > DayConfig.MAX_DAY;
        }

        public bool IsLastNight()
        {
            return _dayEntity.value == DayConfig.MAX_DAY && _dateEntity.value is DateType.Night;
        }

        void IDisposable.Dispose()
        {
            _day?.Dispose();
            _isShift?.Dispose();
        }
    }
}