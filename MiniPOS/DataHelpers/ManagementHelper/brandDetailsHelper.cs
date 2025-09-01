using MiniPOS.Models;
using MiniPOS.Models.BrandModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.DataHelpers.ManagementHelper
{
    public class brandDetailsHelper
    {
        
        public brandAddResponseModel addBrandRequest(brandAddRequestModel value)
        {

            brandAddResponseModel toReturn = new brandAddResponseModel();
            try
            {
                string brandName = value.brand_name;
                string companyId = value.company_id;


                if (!String.IsNullOrEmpty(brandName) && !String.IsNullOrEmpty(companyId))
                {

                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        int _companyId = int.Parse(companyId);
                        var brand = (from x in db.tbl_brand where x.brand_name == brandName && x.fk_comapny==_companyId select x).FirstOrDefault();
                        if (brand == null)
                        {
                            tbl_brand brandAdd = new tbl_brand()
                            {
                               
                                brand_name = brandName,
                                fk_comapny = _companyId
                            };
                            db.tbl_brand.Add(brandAdd);
                            db.SaveChanges();
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "Brand already exists";
                            toReturn.resultCode = "1400";
                        }



                    }
                }
                else
                {
                    toReturn.remarks = "Invalid Request";
                    toReturn.resultCode = "1600";
                }
            }
            catch (Exception ex)
            {
                toReturn.remarks = "An error occurred: " + ex.ToString();
                toReturn.resultCode = "1000";
            }
            return toReturn;
        }
        public brandFetchResponseModel fetchBrandRequest(brandFetchRequestModel value)
         {

            brandFetchResponseModel toReturn = new brandFetchResponseModel();
            try
            {
                string brandId = value.brand_id;
                

                if (!String.IsNullOrEmpty(brandId))
                {
                    int _brandId = int.Parse(brandId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var brand = (from x in db.tbl_brand where x.fk_comapny == _brandId select x).FirstOrDefault();
                        if (brand != null)
                        {
                            toReturn = new brandFetchResponseModel()
                            {
                                brand_id = brand.brand_id.ToString(),
                                brand_name=brand.brand_name
                            };
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "brand does not exists";
                            toReturn.resultCode = "1400";
                        }



                    }
                }
                else
                {
                    toReturn.remarks = "Invalid Request";
                    toReturn.resultCode = "1600";
                }
            }
            catch (Exception ex)
            {
                toReturn.remarks = "An error occurred: " + ex.ToString();
                toReturn.resultCode = "1000";
            }
            return toReturn;
        }
        public brandUpdateResponseModel updatBrandRequest(brandUpdateRequestModel value)
        {

            brandUpdateResponseModel toReturn = new brandUpdateResponseModel();
            try
            {
                string brandId = value.brand_id;

                string brandName = value.brand_name;
                

                if (!String.IsNullOrEmpty(brandId))
                {
                    int _brandId = int.Parse(brandId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var brand = (from x in db.tbl_brand where x.brand_id == _brandId select x).FirstOrDefault();
                        if (brand != null)
                        {
                            brand.brand_name = brandName;
                           
                            db.SaveChanges();
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "brand does not exists";
                            toReturn.resultCode = "1400";
                        }



                    }
                }
                else
                {
                    toReturn.remarks = "Invalid Request";
                    toReturn.resultCode = "1600";
                }
            }
            catch (Exception ex)
            {
                toReturn.remarks = "An error occurred: " + ex.ToString();
                toReturn.resultCode = "1000";
            }
            return toReturn;
        }
        public brandDeleteResponseModel deleteBrandRequest(brandDeleteRequestModel value)
        {

            brandDeleteResponseModel toReturn = new brandDeleteResponseModel();
            try
            {
                string brandId = value.brand_id.ToString();


                if (!String.IsNullOrEmpty(brandId))
                {

                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        int _brandId = int.Parse(brandId);
                        var brand = (from x in db.tbl_brand where x.brand_id == _brandId select x).FirstOrDefault();
                        if (brand != null)
                        {
                            db.tbl_brand.Remove(brand);
                            db.SaveChanges();
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "brand does not exist";
                            toReturn.resultCode = "1400";
                        }



                    }
                }
                else
                {
                    toReturn.remarks = "Invalid Request";
                    toReturn.resultCode = "1600";
                }
            }
            catch (Exception ex)
            {
                toReturn.remarks = "An error occurred: " + ex.ToString();
                toReturn.resultCode = "1000";
            }
            return toReturn;
        }
        public List<brandFetchResponseModel> getBrandList(string company_id)
        {
            List<brandFetchResponseModel> toReturn = new List<brandFetchResponseModel>();
            string companyId = company_id;
            try
            {
                if(!String.IsNullOrEmpty(companyId))
                {
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var data = (from x in db.tbl_brand select x).ToList();
                        if (data.Count > 0)
                        {
                            toReturn = data.Select(x => new brandFetchResponseModel
                            {
                                brand_id = x.brand_id.ToString(),
                                brand_name = x.brand_name.ToString(),

                                remarks = "Success",
                                resultCode = "1100"

                            }).ToList();
                        }
                        else
                        {
                            toReturn.Add(new brandFetchResponseModel() { remarks = "No record exists", resultCode = "1400" });
                        }

                    }
                }
                else
                {
                    toReturn.Add(new brandFetchResponseModel() { remarks = "Invalid Request", resultCode = "1600" });
                }
                

            }
            catch (Exception ex)
            {
                toReturn.Add(new brandFetchResponseModel() { remarks = "An error occurred: " + ex.ToString(), resultCode = "1000" });

            }

            return toReturn;
        }
        
    }
}