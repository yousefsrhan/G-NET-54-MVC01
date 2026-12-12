using PowerGym.Business.ViewModels.Members;

namespace PowerGym.Business.Services.Members;

public interface IMemberService
{
    Task<IEnumerable<MemberIndexViewModel>> GetAllAsync();
    Task<MemberDetailsViewModel?> GetDetailsAsync(int id);
    Task<EditMemberViewModel?> GetForEditAsync(int id);
    Task<HealthRecordDetailsViewModel?> GetHealthRecordAsync(int id);
    Task<(bool Succeeded, string? Error)> CreateAsync(CreateMemberViewModel vm);
    Task<(bool Succeeded, string? Error)> UpdateAsync(EditMemberViewModel vm);
    Task<(bool Succeeded, string? Error)> DeleteAsync(int id);
}
