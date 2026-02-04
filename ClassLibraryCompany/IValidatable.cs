

namespace ClassLibraryCompany
{
    /// <summary>
    ///интерфейс для проверки валидности объекта
    /// </summary>
    public interface IValidatable
    {
        /// <summary>
        ///возвращает true, если объект корректно заполнен
        /// </summary>
        bool IsValid { get; }
    }

}
