namespace Apia.Memory.Branch;

/// <summary>Side of a memory that takes changes, where each new branch is a separate unit of work.</summary>
public interface IMemorizing
{
    /// <summary>New branch.</summary>
    IBranch NewBranch();
}
