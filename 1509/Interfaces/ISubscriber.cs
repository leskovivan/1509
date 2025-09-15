using System.Threading.Tasks;

public interface ISubscriber
{
    Task Subscribe(Subscriber subscriber);
    Task<bool> IsSubscribe(string email);
}
