using GameOff2026.Game.Presentation.View;
using GameOff2026.Game.Presentation.View.Button;

namespace GameOff2026.Game.Presentation.Facade
{
    public sealed class DayFacade
    {
        private readonly DateShiftButtonView _dateShiftButtonView;
        private readonly DayView _dayView;

        public DayFacade(DateShiftButtonView dateShiftButtonView, DayView dayView)
        {
            _dateShiftButtonView = dateShiftButtonView;
            _dayView = dayView;
        }

        public void SetInteractableShift(bool value)
        {
            _dateShiftButtonView.SetInteractable(value);
        }

        public void Render(int value)
        {
            _dayView.Render(value);
        }
    }
}