namespace SistemaDeCadastro.APP.Interface
{
    public interface ILoginAttemptGuard
    {
        TimeSpan? GetRemainingLockout(string email);

        void RegisterFailure(string email);

        void Reset(string email);
    }
}
