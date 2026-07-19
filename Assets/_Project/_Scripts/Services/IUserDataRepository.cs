namespace Meowdoku.Runtime
{
    public interface IUserDataRepository
    {
        UserData Load();
        void Save(UserData userData);
    }
}
