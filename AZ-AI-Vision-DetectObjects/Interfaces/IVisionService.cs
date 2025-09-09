namespace AZ_AI_Vision_DetectObjects.Interfaces
{
    public interface IVisionService
    {
        Task<string> DetectObjectsAsync(string imageUrl);
    }
}
