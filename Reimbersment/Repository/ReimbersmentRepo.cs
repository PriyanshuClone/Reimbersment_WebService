using Microsoft.EntityFrameworkCore;
using Reimbersment.Data;
using Reimbersment.IRepository;
using Reimbersment.Models;

namespace Reimbersment.Repository
{
    public class ReimbersmentRepo : IReimbersmentRepo
    {
        private readonly ReimbersmentDbContext _context;
        public ReimbersmentRepo(ReimbersmentDbContext SD_NemoDbContext)
        {
            _context = SD_NemoDbContext;
        }



        public List<Designation> DesignationList()
        {
            var result = _context.Designations.ToList();
            return result;
        }

        public async Task<List<ReimburshmentMaster>> ReimbursementMasterListAsync(
       CancellationToken cancellationToken = default)
        {
            return await _context.ReimburshmentMasters
                .ToListAsync(cancellationToken);
        }

        public async Task<ReimburshmentMaster> ReimbursementMasterByIdAsync(
            Guid guidReimbursementsId,
            CancellationToken cancellationToken = default)
        {
            var result = await _context.ReimburshmentMasters
                .FindAsync(new object[] { guidReimbursementsId }, cancellationToken);

            return result;
        }

        public async Task<List<Company>> CompanyListAsync()
        {
            return await _context.Companies
                .ToListAsync();
        }

        public async Task<Company?> CompanyByIdAsync(Guid id)
        {
            return await _context.Companies
                .FirstOrDefaultAsync(x => x.CompanyId == id);
        }


        public async Task<ReimburshmentMaster> CreateReimbursementMasterAsync(
    ReimburshmentMaster reimburshmentMaster,
    CancellationToken cancellationToken = default)
        {
            var result = await _context.AddAsync(reimburshmentMaster, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return reimburshmentMaster;
        }


        public async Task<ReimburshmentMaster> ReimbursementMasterUpdateAsync(
    ReimburshmentMaster reimburshmentMaster,
    CancellationToken cancellationToken = default)
        {
            _context.Entry(reimburshmentMaster).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken);
            return reimburshmentMaster;
        }

        //-------------------ReimbursementLimits-------------------


        public async Task<ReimburshmentLimits> CreateReimbursementLimitAsync(
       ReimburshmentLimits reimburshmentLimits,
       CancellationToken cancellationToken = default)
        {
            await _context.AddAsync(reimburshmentLimits, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var result = await _context.ReimburshmentLimits
                .Include(x => x.Designation)
                .FirstOrDefaultAsync(x => x.ReimburshmentLimitsId == reimburshmentLimits.ReimburshmentLimitsId, cancellationToken);

            return result!;
        }

        public async Task<List<ReimburshmentLimits>> ReimbursementLimitListAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.ReimburshmentLimits
                .Include(D => D.Designation)
                .Include(R => R.ReimburshmentMaster)
                .ToListAsync(cancellationToken);
        }

        public async Task<ReimburshmentLimits> ReimbursementLimitByIdAsync(
            Guid guidReimbursementsLimitId,
            CancellationToken cancellationToken = default)
        {
            var result = await _context.ReimburshmentLimits
                .Include(D => D.Designation)
                .Include(R => R.ReimburshmentMaster)
                .FirstOrDefaultAsync(x => x.ReimburshmentLimitsId == guidReimbursementsLimitId, cancellationToken);
            return result;
        }

        public async Task<ReimburshmentLimits> ReimbursementLimitUpdateAsync(
            ReimburshmentLimits reimburshmentLimits,
            CancellationToken cancellationToken = default)
        {
            _context.Entry(reimburshmentLimits).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken);
            return reimburshmentLimits;
        }


        public async Task<List<ReimbursementRequest>> GetReimbursementRequestsByManagerIdAsync(
    Guid managerId,
    CancellationToken cancellationToken = default)
        {
            var reimbursementRequests = await _context.ReimbursementRequests
                .Include(L => L.ReimburshmentLimits)
                .Include(L => L.ReimburshmentMaster)
                .Include(r => r.EmployeeBasicDetail) // To get Employee details
                .Where(r => r.EmployeeBasicDetail.ManagerId == managerId)
                .ToListAsync(cancellationToken);

            return reimbursementRequests;
        }


        //-------------------ReimbursementsHead---------------------------------------

        public async Task<ReimbursementsHead> CreateReimbursementsHeadAsync(
       ReimbursementsHead reimbursementsHead,
       CancellationToken cancellationToken = default)
        {
            var result = await _context.AddAsync(reimbursementsHead, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return reimbursementsHead;
        }

        public async Task<List<ReimbursementsHead>> ReimbursementsHeadListAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.ReimbursementsHeads
                .ToListAsync(cancellationToken);
        }

        public async Task<ReimbursementsHead> ReimbursementsHeadByIdAsync(
            Guid guidReimbursementsHeadId,
            CancellationToken cancellationToken = default)
        {
            var result = await _context.ReimbursementsHeads
                .FindAsync(new object[] { guidReimbursementsHeadId }, cancellationToken);
            return result;
        }

        public async Task<ReimbursementsHead> ReimbursementsHeadUpdateAsync(
            ReimbursementsHead reimbursementsHead,
            CancellationToken cancellationToken = default)
        {
            _context.Entry(reimbursementsHead).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken);
            return reimbursementsHead;
        }




    }
}
