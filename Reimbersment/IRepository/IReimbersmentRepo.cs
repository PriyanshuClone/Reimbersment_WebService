using Reimbersment.Models;

namespace Reimbersment.IRepository
{
    public interface IReimbersmentRepo
    {

        List<Designation> DesignationList();


        Task<List<ReimburshmentMaster>> ReimbursementMasterListAsync(
        CancellationToken cancellationToken = default);

        Task<ReimburshmentMaster> ReimbursementMasterByIdAsync(
            Guid guidReimbursementsId,
            CancellationToken cancellationToken = default);


        Task<List<Company>> CompanyListAsync();
        Task<Company?> CompanyByIdAsync(Guid id);


        Task<ReimburshmentMaster> CreateReimbursementMasterAsync(
    ReimburshmentMaster reimburshmentMaster,
    CancellationToken cancellationToken = default);

        Task<ReimburshmentMaster> ReimbursementMasterUpdateAsync(
    ReimburshmentMaster reimburshmentMaster,
    CancellationToken cancellationToken = default);


        //---------------------------------------------------

        Task<ReimburshmentLimits> CreateReimbursementLimitAsync(
        ReimburshmentLimits reimburshmentLimits,
        CancellationToken cancellationToken = default);

        Task<List<ReimburshmentLimits>> ReimbursementLimitListAsync(
            CancellationToken cancellationToken = default);

        Task<ReimburshmentLimits> ReimbursementLimitByIdAsync(
            Guid guidReimbursementsLimitId,
            CancellationToken cancellationToken = default);

        Task<ReimburshmentLimits> ReimbursementLimitUpdateAsync(
            ReimburshmentLimits reimburshmentLimits,
            CancellationToken cancellationToken = default);

        //------------------------------------------------------
        Task<ReimbursementsHead> CreateReimbursementsHeadAsync(
       ReimbursementsHead reimbursementsHead,
       CancellationToken cancellationToken = default);

        Task<List<ReimbursementsHead>> ReimbursementsHeadListAsync(
            CancellationToken cancellationToken = default);

        Task<ReimbursementsHead> ReimbursementsHeadByIdAsync(
            Guid guidReimbursementsHeadId,
            CancellationToken cancellationToken = default);

        Task<ReimbursementsHead> ReimbursementsHeadUpdateAsync(
            ReimbursementsHead reimbursementsHead,
            CancellationToken cancellationToken = default);



        //----------------------------------------------------
        Task<List<ReimbursementRequest>> GetReimbursementRequestsByManagerIdAsync(
    Guid managerId,
    CancellationToken cancellationToken = default);
        //---------------------------------------------------------------


    }
}
