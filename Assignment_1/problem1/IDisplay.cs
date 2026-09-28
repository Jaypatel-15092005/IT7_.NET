namespace problem1
{
    public interface IDisplay<T>
    {
        void Show(T item);
        void Update(T item);
        void Delete(T item);
    }
}
