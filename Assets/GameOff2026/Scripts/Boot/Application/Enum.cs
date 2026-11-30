namespace GameOff2026.Boot.Application
{
    public enum BootState
    {
        None = 0,
        Init = 1,
        Splash = 2,
        Load = 3,
        Login = 4,
    }

    public enum SplashType
    {
        None = 0,
        Developer = 1,
        PlayFab = 2,
    }

    public enum BootModalType
    {
        None = 0,
        Name = 1,
    }
}