using MiniPOS.Models;
using MiniPOS.Models.SkuModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.DataHelpers.ManagementHelper
{
    public class skuDetailsHelper
    {
        #region skuDetails
        public skuAddResponseModel addSkuRequest(skuAddRequestModel value)
        {

            skuAddResponseModel toReturn = new skuAddResponseModel();
            try
            {

                string skuName = value.sku_name;
                string skuPrice = value.sku_price;
                string skuPackaging = value.sku_packaging;
                string skuGrammage = value.sku_grammage;

                if (!String.IsNullOrEmpty(skuName) && !String.IsNullOrEmpty(skuPrice) && !String.IsNullOrEmpty(skuPackaging) && !String.IsNullOrEmpty(skuGrammage))
                {

                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        int _skuprice = int.Parse(skuPrice);

                        var sku = (from x in db.tbl_sku where x.sku_name == skuName select x).FirstOrDefault();
                        if (sku == null)
                        {

                            tbl_sku skuAdd = new tbl_sku()
                            {
                                sku_name = skuName,
                                sku_price = Convert.ToInt32(skuPrice),
                                sku_grammage = skuGrammage,
                                sku_packaging = skuPackaging
                            };
                            db.tbl_sku.Add(skuAdd);
                            db.SaveChanges();
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "company is exist";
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
        public List<skuFetchResponseModel> getSkuList()
        {
            List<skuFetchResponseModel> toReturn = new List<skuFetchResponseModel>();

            try
            {
                using (db_pos_miniEntities db = new db_pos_miniEntities())
                {
                    var data = (from x in db.tbl_sku select x).ToList();
                    if (data.Count > 0)
                    {
                        toReturn = data.Select(x => new skuFetchResponseModel
                        {
                            sku_id = x.sku_id.ToString(),
                            sku_name = x.sku_name.ToString(),
                            sku_grammage = x.sku_grammage.ToString(),
                            sku_packaging = x.sku_packaging.ToString(),
                            sku_price = x.sku_price.ToString(),
                            remarks = "Success",
                            resultCode = "1100"

                        }).ToList();
                    }
                    else
                    {
                        toReturn.Add(new skuFetchResponseModel() { remarks = "No record exists", resultCode = "1600" });
                    }

                }

            }
            catch (Exception ex)
            {
                toReturn.Add(new skuFetchResponseModel() { remarks = "An error occurred: " + ex.ToString(), resultCode = "1000" });

            }

            return toReturn;
        }
        public skuUpdateResponseModel updateSkuRequest(skuUpdateRequestModel value)
        {

            skuUpdateResponseModel toReturn = new skuUpdateResponseModel();
            try
            {
                string skuId = value.sku_id;

                string skuName = value.sku_name;
                string skuPrice = value.sku_price;
                string skuPackaging = value.sku_packaging;
                string skuGrammage = value.sku_grammage;
                

                if (!String.IsNullOrEmpty(skuId))
                {
                    int _skuId = int.Parse(skuId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var sku = (from x in db.tbl_sku where x.sku_id == _skuId select x).FirstOrDefault();
                        if (sku != null)
                        {
                            sku.sku_name = skuName;
                            sku.sku_price =Convert.ToInt32( skuPrice);
                            sku.sku_grammage = skuGrammage;
                            sku.sku_packaging = skuPackaging;
                            db.SaveChanges();
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "company does not exists";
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
        public skuDeleteResponseModel deleteSkuRequest(skuDeleteRequestModel value)
        {

            skuDeleteResponseModel toReturn = new skuDeleteResponseModel();
            try
            {
                string skuId = value.sku_id.ToString();


                if (!String.IsNullOrEmpty(skuId))
                {

                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        int _skuId = int.Parse(skuId);
                        var sku = (from x in db.tbl_sku where x.sku_id == _skuId select x).FirstOrDefault();
                        if (sku != null)
                        {
                            db.tbl_sku.Remove(sku);
                            db.SaveChanges();
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "Company does not exist";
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
        public skuFetchResponseModel fetchSkuRequest(skuFetchRequestModel value)
        {

            skuFetchResponseModel toReturn = new skuFetchResponseModel();
            try
            {
                string skuId = value.sku_id;


                if (!String.IsNullOrEmpty(skuId))
                {
                    int _skuId = int.Parse(skuId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var sku = (from x in db.tbl_sku where x.sku_id == _skuId select x).FirstOrDefault();
                        if (sku != null)
                        {
                            toReturn = new skuFetchResponseModel()
                            {
                                sku_name = sku.sku_name,
                                sku_price = sku.sku_price.ToString(),
                                sku_packaging = sku.sku_packaging,
                                sku_grammage = sku.sku_grammage

                            };
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "company does not exists";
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
        #endregion
    }
}