using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Productivity.Context;
using Productivity.Models;
using System.Globalization;

namespace Productivity.Services
{
    public class Service
    {
        private readonly dbContext _context;

        public Service(dbContext context)
        {
            _context = context;
        }

        #region Productivity

        public async Task<List<Category>> GetCategory()
        {
            int[] NotIn = new int[8];
            return await _context.productivity_category.Where(x=> !NotIn.Contains(x.id)).ToListAsync();
        }
        public async Task<List<Provider>> GetProvider()
        {
            return await _context.provider
                .FromSqlRaw("select id as Id, name as HospitalName from provider")
                .ToListAsync();
        }
        public async Task<List<ProductivityViewModel>> GetProductivity(string PartisipantName, int? idCategory, string hospital, DateTime? startDate, DateTime? endDate, string User)
        {
            return await _context.ProductivitySearch
                .FromSqlRaw("EXEC SP_ProductivitySearch @partisipantName = {0}, @idCategory = {1}, @hospital = {2}, @startDate = {3}, @endDate = {4}, @Users = {5}", PartisipantName, idCategory, hospital, startDate, endDate,User)
                .ToListAsync();
        }
        public async Task<SearchCardNo> productivitySearchbyCardNo(string CardNo)
        {
            return await _context.productivitySearchbyCardNo
                .FromSqlRaw("select b.id as ID,b.client_card_no as CardNo,p.policy_information as Asurance,b.member_name as [Name] from policy p join beneficiary b on b.policy_id=p.Id where b.client_card_no= {0}", CardNo)
                .FirstOrDefaultAsync();
        }
        
        public async Task<bool> ProductivityInsert(ProductivityViewModel model)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync("EXEC SP_Productivity_Insert " +
                    "@Asuransi = {0}," +
                    "@CardNumber = {1}," +
                    "@Name = {2}," +
                    "@Hospital = {3}," +
                    "@AdmissionDate = {4}," +
                    "@MedicalInformationReceivedDate = {5}," +
                    "@IssueDate = {6}," +
                    "@CreatedDate = {7}," +
                    "@createdBy = {8}," +
                    "@nik = {9}," +
                    "@issueRangeTime = {10}," +
                    "@sla = {11}," +
                    "@CategoryId = {12}",
                model.Asurance,
                model.CardNo,
                model.Name,
                model.Hospital,
                model.AdmissionDate,
                model.MedicalInformationReceivedDate,
                model.IssueDate,
                model.CreatedDate,
                model.CreatedBy,
                model.NIK,
                model.IssueRangeTime,
                model.SLA,
                model.CategoryId);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }
        public async Task<bool> ProductivityUpdate(ProductivityViewModel model)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync("EXEC SP_Productivity_Update " +
                    "@Asuransi = {0}," +
                    "@CardNumber = {1}," +
                    "@Name = {2}," +
                    "@Hospital = {3}," +
                    "@AdmissionDate = {4}," +
                    "@MedicalInformationReceivedDate = {5}," +
                    "@IssueDate = {6}," +
                    "@UpdateDate = {7}," +
                    "@UpdateBy = {8}," +
                    "@nik = {9}," +
                    "@issueRangeTime = {10}," +
                    "@sla = {11}," +
                    "@CategoryId = {12}," +
                    "@Id = {13}",
                model.Asurance,
                model.CardNo,
                model.Name,
                model.Hospital,
                model.AdmissionDate,
                model.MedicalInformationReceivedDate,
                model.IssueDate,                
                model.UpdateDate,
                model.UpdateBy,
                model.NIK,
                model.IssueRangeTime,
                model.SLA,
                model.CategoryId,
                model.ID);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> DeleteProductivity(int Id)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync("EXEC SP_Productivity_Delete @Id = {0}",
                Id);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<ProductivityViewModel> GetProductivity(int Id)
        {
            try
            {
                var Productivity = await _context.ProductivitySearch.FromSqlRaw("EXEC SP_Productivity_Detail @Id = {0}", Id).ToListAsync();

                return Productivity.FirstOrDefault();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region Monitoring
       
        public async Task<List<MonitoringViewModel>> GetMonitoring(string employeeName, string policyInfo, string hospital, DateTime? startDate, DateTime? endDate, string User)
        {
            return await _context.MonitoringSearch
                .FromSqlRaw("EXEC SP_MonitoringSearch @employeeName = {0}, @policyInformation = {1}, @hospital = {2}, @startDate = {3}, @endDate = {4}, @Users = {5}", employeeName, policyInfo, hospital, startDate, endDate, User)
                .ToListAsync();
        }

        public async Task<List<Provider>> GetMedicalService()
        {
            return await _context.provider
                .FromSqlRaw("select id as Id, name as MedicalServiceName from medical_service")
                .ToListAsync();
        }

        public async Task<SearchCases> MonitoringSearchbyCases(int CaseID)
        {
            SearchCases cases = new SearchCases();
            try
            {
                cases = await _context.SearchbyCases
                .FromSqlRaw("SELECT " +
                "c.id as ID, " +
                "p.policy_no as PolicyNo, " +
                "b.client_member_id as MemberNo, " +
                "b.member_name as MemberName, " +
                "pr.id as ProviderID, " +
                "pr.name as ProviderName, " +
                "p.Id as PolicyInformationID, " +
                "p.policy_information as PolicyInformation, " +
                "c.admission_date as AdmissionDate, " +
                "ms.Id as MedicalServiceID, " +
                "ms.name as MedicalServiceName, " +
                "s.id as StatusID, " +
                "s.name as StatusName " +
                "from dbo.cases c " +
                "JOIN beneficiary b ON b.id = c.beneficiary_id " +
                "JOIN dbo.policy p ON b.policy_id = p.id " +
                "JOIN dbo.provider pr ON c.provider_id = pr.id " +
                "JOIN dbo.status s ON c.case_status_id = s.id " +
                "join medical_service ms on c.medical_service_id=ms.Id " +
                "JOIN beneficiary_plan bp on b.id = bp.beneficiary_id  where c.id= {0}", CaseID)
                .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
               var message = ex.Message;
            }

            return cases;
        }
        public async Task<bool> MonitoringInsert(MonitoringViewModel model)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync("EXEC SP_Monitoring_Insert " +
                    "@nik_karyawan = {0}," +
                    "@case_id = {1}," +
                    "@no_polis = {2}," +
                    "@nama_member = {3}," +
                    "@member_no = {4}," +
                    "@medical_service_id = {5}," +
                    "@provider_id = {6}," +
                    "@policy_information_id = {7}," +
                    "@admission_date = {8}," +
                    "@status_id = {9}," +
                    "@createdBy = {10}," +
                    "@remarks = {11}",
                model.NIK,
                model.CaseID,
                model.PolicyNo,
                model.MemberName,
                model.MemberNo,
                model.MedicalServiceID,
                model.ProviderID,
                model.PolicyInformationID,
                model.AdmissionDate,
                model.StatusID,
                model.CreatedBy,
                model.Remark);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        public async Task<bool> MonitoringUpdate(MonitoringViewModel model)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync("EXEC SP_Monitoring_Update " +
                    "@id = {0}, "+
                    "@nik_karyawan = {1}," +
                    "@case_id = {2}," +
                    "@no_polis = {3}," +
                    "@nama_member = {4}," +
                    "@member_no = {5}," +
                    "@medical_service_id = {6}," +
                    "@provider_id = {7}," +
                    "@policy_information_id = {8}," +
                    "@admission_date = {9}," +
                    "@status_id = {10}," +
                    "@updateBy = {11}," +
                    "@remarks = {12}",
                model.ID,
                model.NIK,
                model.CaseID,
                model.PolicyNo,
                model.MemberName,
                model.MemberNo,
                model.MedicalServiceID,
                model.ProviderID,
                model.PolicyInformationID,
                model.AdmissionDate,
                model.StatusID,
                model.UpdateBy,
                model.Remark);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> DeleteMonitoring(int Id)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync("EXEC SP_Monitoring_Delete @Id = {0}",
                Id);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<MonitoringViewModel> GetMonitoring(int Id)
        {
            try
            {
                var monitorings = await _context.MonitoringSearch.FromSqlRaw("EXEC SP_Monitoring_Detail @Id = {0}", Id).ToListAsync();

                return monitorings.FirstOrDefault();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region Reporting
        
        public async Task<List<ProductivityViewModel>> ProductivityReport(int categoryId,int Month,int Year, string User)
        {
            return await _context.ProductivitySearch
                .FromSqlRaw("EXEC SP_ProductivityReport @CategoryId = {0}, @Month = {1}, @Year = {2}, @Users = {3}", categoryId, Month, Year, User)
                .ToListAsync();
        }

        #endregion

        #region Users
        public async Task<List<Users>> GetUsersOps()
        {
            return await _context.users
                 .FromSqlRaw("select id as ID,[username] as Username ,[fullname] as FullName from users where role_id=2")
                 .ToListAsync();
        }
        #endregion
    }
}
