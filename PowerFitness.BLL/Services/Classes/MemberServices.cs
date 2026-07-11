using AutoMapper;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.ViewModels.MembersViewModels;
using GymSystem.DAL.Entities;
using GymSystem.DAL.Repositories.Classes;
using GymSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.BLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentServices attachmentServices;

        public MemberServices(IUnitOfWork unitOfWork, IMapper mapper,IAttachmentServices attachmentServices)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            this.attachmentServices = attachmentServices;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync( ct:ct);

            return _mapper.Map<List<MemberViewModel>>(members);
        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null) return null;

            var memberVM = _mapper.Map<MemberViewModel>(member);

            var activeMembership = await _unitOfWork.GetRepository<Membership>()
                .FirstOrDefaultAsync(mb => mb.MemberId == memberId && mb.EndDate >= DateTime.Now, ct : ct);

            if (activeMembership is not null)
            {
                var activePlan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(activeMembership.PlanId, ct);
                memberVM.PlanName = activePlan?.Name;
                memberVM.MembershipStartDate = activeMembership.CreatedAt.ToShortDateString();
                memberVM.MembershipEndDate = activeMembership.EndDate.ToShortDateString();
            }

            return memberVM;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct = default)
        {
            var record = await _unitOfWork.GetRepository<HealthRecord>()
                .FirstOrDefaultAsync(r => r.MemberId == memberId, ct : ct);
            return record is null ? null : _mapper.Map<HealthRecordViewModel>(record);
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            

            return member is null ? null : _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var memberRepo = _unitOfWork.GetRepository<Member>();

            if (await memberRepo.AnyAsync(m => m.Email == model.Email, ct)) return false;
            if (await memberRepo.AnyAsync(m => m.Phone == model.Phone, ct)) return false;

            var member = _mapper.Map<Member>(model);

            var NewPhotoName = await attachmentServices.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MemberPictures", ct);

            if(string.IsNullOrEmpty(NewPhotoName)) return false;
            member.Photo = NewPhotoName;

           

            memberRepo.Add(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default)
        {
            var MemberRepo = _unitOfWork.GetRepository<Member>();
            var member = await MemberRepo.GetByIdAsync(memberId, ct);
            if (member is null) return false;


            var HasFutureSessions = await _unitOfWork.GetRepository<Booking>().AnyAsync(b => b.MemberId == memberId && b.Session.StartDate > DateTime.Now);
            if (HasFutureSessions) return false;

            MemberRepo.Delete(member);

            if (member.Photo is not null)
            {
                attachmentServices.Delete(member.Photo, "MemberPictures");
            }

            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);
            if (member is null) return false;

            var memberRepo = _unitOfWork.GetRepository<Member>();
            if (await memberRepo.AnyAsync(m => m.Email == model.Email && m.Id != id, ct)) return false;
            if (await memberRepo.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct)) return false;

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;

            memberRepo.Update(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }
    }

}
