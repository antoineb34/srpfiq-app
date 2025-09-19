namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IHasCreated { DateTime CreatedDate { get; set; } }
    public interface IHasLastModified { DateTime LastModifiedDate { get; set; } }
    public interface IAuditable : IHasCreated, IHasLastModified { }

}