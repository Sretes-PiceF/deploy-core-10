namespace BlazorApp.Services
{
    public class CounterService
    {
        private int _currentCount = 0;

        public int CurrentCount
        {
            get => _currentCount;
            private set
            {
                if (_currentCount != value)
                {
                    _currentCount = value;
                    NotifyStateChanged();
                }
            }
        }

        public event Action? OnChange;

        public void IncrementCount()
        {
            CurrentCount++;
        }

        public void DecrementCount()
        {
            CurrentCount--;
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
