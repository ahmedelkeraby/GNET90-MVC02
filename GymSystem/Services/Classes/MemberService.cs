using AutoMapper;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.MemberView;
using GymSystem.Entites;

namespace GymSystem.Services.Classes
{
    public class MemberService : IMemberServices
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IMemberShipRepository _memberShipRepo;
        private readonly IMapper _autoMapper;
        private readonly IAttachmentServices _attachmentServices;
        private const string PhotosFolder = "MembersPictures";

        public MemberService(IMemberRepository memberRepo, IMemberShipRepository memberShipRepo,
            IMapper autoMapper,IAttachmentServices attachmentServices)
        {
            _memberRepo = memberRepo;
            _memberShipRepo = memberShipRepo;
            _autoMapper = autoMapper;
            _attachmentServices = attachmentServices;
        }
        
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            
            var isOldEnough = DateOnly.FromDateTime(model.DateOfBirth) <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;
            var isPhoneExist = await _memberRepo.AnyAsync(M => M.Phone == model.Phone, ct);
            if (isPhoneExist)
                return false;
            var isEmailExist = await _memberRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExist)
                return false;
            await using var PhotoStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachmentServices.UploadFile(PhotoStream,model.PhotoFile.FileName,PhotosFolder,ct);
            if (string.IsNullOrEmpty(photo))
                return false;
            
            
            var member = _autoMapper.Map<Member>(model);
            member.Photo = photo; 
            
            var result = await _memberRepo.AddAsync(member, ct);
            if (result == 0)
                _attachmentServices.Delete(photo, PhotosFolder);
            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null)
                return false;
            var hasActiveMembership = await _memberShipRepo.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now, ct);
            if (hasActiveMembership)
                return false;

            var result = await _memberRepo.DeleteAsync(member, ct) > 0;
            if(result)
            {
                _attachmentServices.Delete(member.Photo, PhotosFolder);
            }
            return result;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            return _autoMapper.Map<IEnumerable<MemberViewModel>>(members);

        }

        

        public async Task<MemberDetailsViewModel> GetMemberDetailedAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithMemberShipAsync(id, ct);
            if (member is null)
                return null;
            return _autoMapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(m => m.Id == id, false, ct);
            if (member is null)
                return null;
            return _autoMapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepo.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (member is null)
                return false;
            var isPhoneExist = await _memberRepo.AnyAsync(M => M.Phone == model.Phone && M.Id != id, ct);
            if (isPhoneExist)
                return false;
            var isEmailExist = await _memberRepo.AnyAsync(M => M.Email == model.Email && M.Id != id, ct);
            if (isEmailExist)
                return false;

            _autoMapper.Map<UpdateMemberViewModel,Member>(model,member);
            var result = await _memberRepo.UpdateAsync(member,ct);
            return result > 0;
        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _memberRepo.GetPhoto(id, ct);

        }
    }
}
