using Microsoft.EntityFrameworkCore;
using TaskjooSite.Application.Extensions;
using TaskjooSite.Application.Mappers.Reportage;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Application.Statics;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.Reportage;
using TaskjooSite.Domain.Models.Reportage;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Reportage;
using TopLearn.Domain.Contracts;


namespace TaskjooSite.Application.Services.Implementations;

public class ReportageService(IReportageRepository reportageRepository) : IReportageService
{
    public async Task<AdminSideFilterReportageViewModel> AdminFilterAsync(AdminSideFilterReportageViewModel filter)
    {
        filter ??= new();

        var order = Filter.GenerateOrders<Reportage>();
        var conditions = Filter.GenerateConditions<Reportage>();

        #region Filter

        if (!string.IsNullOrEmpty(filter.Title))
            conditions.Add(s => EF.Functions.Like(s.Title, $"%{filter.Title.Trim()}%"));

        switch (filter.ReportageLocation)
        {
            case FilterReportageLocation.All:
                break;
            case FilterReportageLocation.Top:
                conditions.Add(s => s.ReportageLocation == ReportageLocation.Top);
                break;
            case FilterReportageLocation.Bottom:
                conditions.Add(s => s.ReportageLocation == ReportageLocation.Bottom);
                break;
        }


        switch (filter.ReportageSection)
        {
            case FilterReportageSection.All:
                break;
            case FilterReportageSection.Course:
                conditions.Add(s => s.ReportageSection == ReportageSection.Course);
                break;
            case FilterReportageSection.Blog:
                conditions.Add(s => s.ReportageSection == ReportageSection.Blog);
                break;
            case FilterReportageSection.CourseAndBlog:
                conditions.Add(s => s.ReportageSection == ReportageSection.CourseAndBlog);
                break;
        }

        switch (filter.DeleteStatus)
        {
            case DeleteStatus.NotDeleted:
                conditions.Add(s => !s.IsDeleted);
                break;
            case DeleteStatus.All:
                break;
            case DeleteStatus.Deleted:
                conditions.Add(s => s.IsDeleted);
                break;
        }

        #endregion

        await reportageRepository.FilterAsync(filter, conditions, s => s.ToAdminSideReportageViewModel(), order);
        return filter;
    }

    public async Task<Result> CreateReportageAsync(AdminSideCreateReportageViewModel model)
    {
        #region Convert Date

        DateTime? fromDate = null;
        DateTime? toDate = null;
        if (!string.IsNullOrWhiteSpace(model.FromDate))
        {
            try
            {
                fromDate = model.FromDate.ToMiladiDateTime();
            }
            catch 
            {
                return Result.Failure(ErrorMessages.DateConvertError);
            }
        }

        if (!string.IsNullOrWhiteSpace(model.ToDate))
        {
            try
            {
                toDate = model.ToDate.ToMiladiDateTime();
            }
            catch 
            {
                return Result.Failure(ErrorMessages.DateConvertError);
            }
        }

        #endregion

        #region Validation

        if (model.FromDate?.ToMiladiDateTime() > model.ToDate?.ToMiladiDateTime())
            return Result.Failure(ErrorMessages.StartDateBiggerThanEndDateError);

        #endregion

        var reportage = model.ToReportage();

        reportage.FromDate = fromDate;
        reportage.ToDate = toDate;

        #region Upload Image

           
        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.ReportagePath,  384, 269, FilePaths.ReportageThumbPath, deleteFileName: reportage.Image);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            reportage.Image = result.Value;
        }

        #endregion

        await reportageRepository.InsertAsync(reportage);
        await reportageRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.InsertSuccessfullyDone);
    }

    public async Task<Result<AdminSideUpdateReportageViewModel>> FillModelForEditAsync(short id)
    {
        if (id < 1) return Result.Failure<AdminSideUpdateReportageViewModel>(ErrorMessages.BadRequestError);

        var modelFromDatabase = await reportageRepository.GetByIdAsync(id);

        if (modelFromDatabase is null)
            return Result.Failure<AdminSideUpdateReportageViewModel>(ErrorMessages.NotFoundError);

        return modelFromDatabase.ToAdminSideUpdateReportageViewModel();
    }

    public async Task<Result> UpdateReportageAsync(AdminSideUpdateReportageViewModel model)
    {
        if (model.Id < 1) return Result.Failure<AdminSideUpdateReportageViewModel>(ErrorMessages.BadRequestError);

        var modelFromDatabase = await reportageRepository.GetByIdAsync(model.Id);

        if (modelFromDatabase is null)
            return Result.Failure<AdminSideUpdateReportageViewModel>(ErrorMessages.NotFoundError);
        
        #region Convert Date

        DateTime? fromDate = null;
        DateTime? toDate = null;
        if (!string.IsNullOrWhiteSpace(model.FromDate))
        {
            try
            {
                fromDate = model.FromDate.ToMiladiDateTime();
            }
            catch
            {
                return Result.Failure(ErrorMessages.DateConvertError);
            }
        }

        if (!string.IsNullOrWhiteSpace(model.ToDate))
        {
            try
            {
                toDate = model.ToDate.ToMiladiDateTime();
            }
            catch
            {
                return Result.Failure(ErrorMessages.DateConvertError);
            }
        }

        #endregion

        #region Validation

        if (model.FromDate?.ToMiladiDateTime() > model.ToDate?.ToMiladiDateTime())
            return Result.Failure(ErrorMessages.StartDateBiggerThanEndDateError);

        #endregion

        modelFromDatabase.FromDate = fromDate;
        modelFromDatabase.ToDate = toDate;

        #region Upload Image

        if (model.Image is not null)
        {
            var result = await model.Image.AddImageToServer(FilePaths.ReportagePath,  384, 269, FilePaths.ReportageThumbPath, deleteFileName: model.ImageName);
            if (result.IsFailure)
                return Result.Failure(result.Message);
            model.ImageName = result.Value;
        }
        #endregion
        
        model.UpdateReportage(modelFromDatabase);

        reportageRepository.Update(modelFromDatabase);
        await reportageRepository.SaveChangesAsync();
        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeleteOrRecoverReportageAsync(short id)
    {
        if (id < 1) return Result.Failure<AdminSideUpdateReportageViewModel>(ErrorMessages.BadRequestError);

        var modelFromDatabase = await reportageRepository.GetByIdAsync(id);

        if (modelFromDatabase is null)
            return Result.Failure<AdminSideUpdateReportageViewModel>(ErrorMessages.NotFoundError);
        reportageRepository.SoftDeleteOrRecover(modelFromDatabase);
        await reportageRepository.SaveChangesAsync();
        return Result.Success();
    }
}