using MiniPOS.Models;
using MiniPOS.Models.ProductModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.DataHelpers.ManagementHelper
{
    public class productDetailsHelper
    {
        #region productDetails
        public productAddResponseModel addProductRequest(productAddRequestModel value)
        {

            productAddResponseModel toReturn = new productAddResponseModel();
            try
            {

                string productName = value.product_name;
                string brandId = value.brand_id;
                

                if (!String.IsNullOrEmpty(productName) && !String.IsNullOrEmpty(brandId))
                {
                    int _brandId = int.Parse(brandId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var product = (from x in db.tbl_product where x.fk_brand == _brandId && x.product_name==productName select x).FirstOrDefault();
                        if (product == null)
                        {
                            tbl_product productAdd = new tbl_product()
                            {
                                fk_brand= _brandId,
                                product_name = productName,
                               
                            };
                            db.tbl_product.Add(productAdd);
                            db.SaveChanges();
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "product already exists";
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
        public List<productFetchResponseModel> getProductList(string company_id)
        {
          
            List<productFetchResponseModel> toReturn = new List<productFetchResponseModel>();
            string companyId = company_id;
            try
            {
                if (!String.IsNullOrEmpty(companyId))
                {
                    int _companyId = int.Parse(companyId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        // var data = (from x in db.tbl_product select x).ToList();
                        var data = (from x in db.tbl_brand
                                    join n in db.tbl_product
                                    on x.brand_id equals n.fk_brand
                                    where x.fk_comapny==_companyId
                                    select new
                                    {
                                        porduct_id = n.product_id,
                                        product_name = n.product_name,
                                        fk_brand = n.fk_brand,
                                        brand_name = x.brand_name,
                                        remarks = "Success",
                                        resultCode = "1100"
                                    }).ToList();



                        if (data.Count > 0)
                        {
                            toReturn = data.Select(x => new productFetchResponseModel
                            {
                                product_id = x.porduct_id.ToString(),
                                product_name = x.product_name.ToString(),
                                brand_name = x.brand_name.ToString(),
                                fk_brand = x.fk_brand.ToString(),

                                remarks = "Success",
                                resultCode = "1100"

                            }).ToList();
                        }
                        else
                        {
                            toReturn.Add(new productFetchResponseModel() { remarks = "No record exists", resultCode = "1600" });
                        }

                    }
                }
                else
                {
                    toReturn.Add(new productFetchResponseModel() { remarks = "Invalid Request", resultCode = "1600" });
                }

            }
            catch (Exception ex)
            {
                toReturn.Add(new productFetchResponseModel() { remarks = "An error occurred: " + ex.ToString(), resultCode = "1000" });

            }

            return toReturn;
        }
        public productUpdateResponseModel updateProductRequest(productUpdateRequestModel value)
        {

            productUpdateResponseModel toReturn = new productUpdateResponseModel();
            try
            {
                string productId = value.product_id;

                string productName = value.product_name;

                if (!String.IsNullOrEmpty(productId))
                {
                    int _productid = int.Parse(productId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var product = (from x in db.tbl_product where x.product_id == _productid select x).FirstOrDefault();
                        if (product != null)
                        {
                            product.product_name = productName;
                            db.SaveChanges();
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "product does not exists";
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
        public productDeleteResponseModel deleteProductRequest(productDeleteRequestModel value)
        {

            productDeleteResponseModel toReturn = new productDeleteResponseModel();
            try
            {
                string productId = value.product_id.ToString();


                if (!String.IsNullOrEmpty(productId))
                {

                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        int _productId = int.Parse(productId);
                        var product = (from x in db.tbl_product where x.product_id == _productId select x).FirstOrDefault();
                        if (product != null)
                        {
                            db.tbl_product.Remove(product);
                            db.SaveChanges();
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "Product does not exist";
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
        public productFetchResponseModel fetchProductRequest(productFetchRequestModel value)
        {

            productFetchResponseModel toReturn = new productFetchResponseModel();
            try
            {
                string productId = value.product_id;


                if (!String.IsNullOrEmpty(productId))
                {
                    int _productId = int.Parse(productId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var product = (from x in db.tbl_product
                                       join y in db.tbl_brand on x.fk_brand equals y.brand_id
                                       where x.product_id == _productId
                                       select new { x.product_id,x.product_name,y.brand_id,y.brand_name}).FirstOrDefault();
                        if (product != null)
                        {
                            toReturn = new productFetchResponseModel()
                            {
                                product_name = product.product_name,
                                brand_name = product.brand_name.ToString(),
                                product_id = product.product_id.ToString(),
                                fk_brand = product.brand_id.ToString()
                            };
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "Product does not exists";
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