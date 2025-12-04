using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.Data.SqlClient;
using System.Data;



namespace EcommerceProjectDotNetCore.NTier
{

    public interface IAreaTblServices
    {
        Task<string> AddArea(AreaTblDTO Model);

        Task<string> UpdateAreaTbl(int AreaPId, AreaTblDTO Model);

        Task<string> DeleteArea(int AreaPId);
        Task<Dictionary<string, object>> GetByAreaId(int AreaPId);
        Task<Dictionary<string, object>> GetAreaList();
    }

    public class AreaTblServices : ICityTblServices
    {
        public Task<string> AddCity(CityTblDTO Model)
        {
            throw new NotImplementedException();
        }

        public Task<string> DeleteCity(int CityPId)
        {
            throw new NotImplementedException();
        }

        public Task<Dictionary<string, object>> GetByCityId(int CityPId)
        {
            throw new NotImplementedException();
        }

        public Task<Dictionary<string, object>> GetCityList()
        {
            throw new NotImplementedException();
        }

        public Task<string> UpdateCity(int CityPId, CityTblDTO Model)
        {
            throw new NotImplementedException();
        }
    }
}
