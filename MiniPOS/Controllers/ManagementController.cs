using MiniPOS.DataHelpers.ManagementHelper;
using MiniPOS.Models.BrandModel;
using MiniPOS.Models.CompanyModel;
using MiniPOS.Models.MailingModel;
using MiniPOS.Models.ProductModel;
using MiniPOS.Models.SupplierModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MiniPOS.Controllers
{
    public class ManagementController : Controller
    {
        #region Views
        public ActionResult Comapny()
        {
            return View();
        }
        public ActionResult Brands()
        {
            return View();
        }
        public ActionResult Products()
        {
            return View();
        }
        public ActionResult SKU()
        {
            return View();
        }
        public ActionResult Suppliers()
        {
            return View();
        }
        public ActionResult Customers()
        {
            return View();
        }
        public ActionResult Users()
        {
            return View();
        }
        #endregion
        #region Fetch Methods
        
        [HttpPost]
        public ActionResult fetchSKUList()
        {
            return Json("");
        }
        [HttpPost]
        public ActionResult fetchSupplierList()
        {
            return Json("");
        }
        [HttpPost]
        public ActionResult fetchCustomerList()
        {
            return Json("");
        }
        [HttpPost]
        public ActionResult fetchUserList()
        {
            return Json("");
        }
        #endregion
        #region Comapny Details
        #region companyInfo
        [HttpPost]
        public ActionResult addCompany(string personName, string companyName, string personEmail, string personPhoneNo)
        {
            var comapny = new companyAddRequestModel()
            {
                company_contactPerson = personName,
                company_name = companyName,
                company_contactPersonEmail = personEmail,
                company_contactPersonContact = personPhoneNo
            };

            companyAddResponseModel response = new companyDetailsHelper().addComapnyRequest(comapny);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult updateCompany(string personName, string companyName, string personEmail, string personPhoneNo)
        {
            string companyId = Request.Cookies["pos_user"]["company"].ToString();
            var comapny = new companyUpdateRequestModel()
            {
                comapny_id = companyId,
                company_contactPerson = personName,
                company_name = companyName,
                company_contactPersonEmail = personEmail,
                company_contactPersonContact = personPhoneNo
            };

            companyUpdateResponseModel response = new companyDetailsHelper().updateComapnyRequest(comapny);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult deleteCompany(string companyId)
        {

            var comapny = new companyDeleteRequestModel()
            {
                comapny_id = companyId
            };

            companyDeleteResponseModel response = new companyDetailsHelper().deleteComapnyRequest(comapny);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult fetchCompany()
        {
            string companyId = Request.Cookies["pos_user"]["company"].ToString();
            var comapny = new companyFetchRequestModel()
            {
                comapny_id = companyId,

            };

            companyFetchResponseModel response = new companyDetailsHelper().fetchComapnyRequest(comapny);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult listCompany()
        {
            List<companyFetchResponseModel> response = new companyDetailsHelper().getCompanyList();
            var json = Json(response);
            json.MaxJsonLength = int.MaxValue;
            return json;
        }
        #endregion
        #region mailing Details
        
        [HttpPost]
        public ActionResult fetchMailing()
        {
            string companyId = Request.Cookies["pos_user"]["company"].ToString();
            var mailing = new mailingFetchRequestModel()
            {
                comapny_id = companyId,

            };

            mailingFetchResponseModel response = new companyDetailsHelper().fetchMailingRequest(mailing);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult updateMailing(string mailingPhone, string mailingEmail, string mailingAddress)
        {
            string comapnyId = Request.Cookies["pos_user"]["company"].ToString();
            var mailing = new mailingUpdateRequestModel()
            {
                comapny_id = comapnyId,
                mailing_email = mailingEmail,
                mailing_phoneNo = mailingPhone,
                mailing_address = mailingAddress

            };

            mailingUpdateResponseModel response = new companyDetailsHelper().updateMailingRequest(mailing);
            var json = Json(response);
            return json;
        }
        #endregion
        #region logo
        public ActionResult fetchLogo()
        {
            string companyId = Request.Cookies["pos_user"]["company"].ToString();
            var logo = new logoFetchRequestModel()
            {
                comapny_id = companyId,

            };

            logoFetchResponseModel response = new companyDetailsHelper().fetchLogoRequest(logo);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult updateLogo()
        {
            var logo = new logoUpdateRequestModel();
            string fileName = "";
            string fileSize = "";
            string fileExtension = "";
            try
            {
                if (Request.Files.Count > 0)
                {
                    HttpPostedFileBase file = Request.Files[0];
                    fileName = file.FileName;
                    //fsize = file.ContentLength;
                    if (file != null && file.ContentLength > 0)
                    {
                        using (BinaryReader b = new BinaryReader(file.InputStream))
                        {
                            byte[] binData = b.ReadBytes(file.ContentLength);
                            string base64Image = Convert.ToBase64String(binData);
                            logo.logo_data = base64Image;
                            logo.logo_ext = Path.GetExtension(fileName).Replace('.',' ').Trim();
                            logo.logo_size = (file.ContentLength / 1024).ToString();
                            logo.company_id = Request.Cookies["pos_user"]["company"].ToString();
                        }
                        logoUpdateResponseModel response = new companyDetailsHelper().updateLogoRequest(logo);
                        var json = Json(response);
                        return json;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Message = "Error in saving file"
                });
            }
            return Json("Success");
        }
        #endregion
        #endregion
        #region Brand
        [HttpPost]
        public ActionResult fetchBrandList()
        {
            string companyId = Request.Cookies["pos_user"]["company"].ToString();
            List<brandFetchResponseModel> response = new brandDetailsHelper().getBrandList(companyId);
            var json = Json(response);
            json.MaxJsonLength = int.MaxValue;
            return json;
        }
        [HttpPost]
        public ActionResult fetchBrand(string brand_id )
        {
            var brand = new brandFetchRequestModel()
            {
                brand_id = brand_id,
                
           

            };

            brandFetchResponseModel response = new brandDetailsHelper().fetchBrandRequest(brand);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult addBrand(string brandName)
        {
            string companyId = Request.Cookies["pos_user"]["company"].ToString();
            var brand = new brandAddRequestModel()
            {

                brand_name = brandName,
                company_id = companyId


            };

            brandAddResponseModel response = new brandDetailsHelper().addBrandRequest(brand);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult deleteBrand(string brandId)
        {

            var brand = new brandDeleteRequestModel()
            {
                brand_id = brandId
            };

            brandDeleteResponseModel response = new brandDetailsHelper().deleteBrandRequest(brand);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult updateBrand(string brandName,string brandId)
        {
            var brand = new brandUpdateRequestModel()
            {
                brand_id = brandId,
                brand_name = brandName
            };

            brandUpdateResponseModel response = new brandDetailsHelper().updatBrandRequest(brand);
            var json = Json(response);
            return json;
        }
        #endregion
        #region Product
        [HttpPost]
        public ActionResult addProduct(string productName,string brandId)
        {
            var product = new productAddRequestModel()
            {
                product_name = productName,
               brand_id = brandId
            };

            productAddResponseModel response = new productDetailsHelper().addProductRequest(product);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult updateProduct(string productName, string productId)
        {
            var product = new productUpdateRequestModel()
            {
                product_id = productId,
                product_name = productName
            };
            productUpdateResponseModel response = new productDetailsHelper().updateProductRequest(product);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult deleteProduct(string productId)
        {

            var product = new productDeleteRequestModel()
            {
                product_id = productId
            };

            productDeleteResponseModel response = new productDetailsHelper().deleteProductRequest(product);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult fetchProduct(string productId)
        {
            var product = new productFetchRequestModel()
            {
                product_id = productId,
            };

            productFetchResponseModel response = new productDetailsHelper().fetchProductRequest(product);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult fetchProductList()
        {
            string companyId = Request.Cookies["pos_user"]["company"].ToString();
            List<productFetchResponseModel> response = new productDetailsHelper().getProductList(companyId);
            var json = Json(response);
            json.MaxJsonLength = int.MaxValue;
            return json;
       
        }
        #endregion
    
        #region skuInfo
        [HttpPost]
        public ActionResult addsku(string personName, string companyName, string personEmail, string personPhoneNo)
        {
            var comapny = new companyAddRequestModel()
            {
                company_contactPerson = personName,
                company_name = companyName,
                company_contactPersonEmail = personEmail,
                company_contactPersonContact = personPhoneNo
            };

            companyAddResponseModel response = new companyDetailsHelper().addComapnyRequest(comapny);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult updateSku(string personName, string companyName, string personEmail, string personPhoneNo)
        {
            string companyId = Request.Cookies["pos_user"]["company"].ToString();
            var comapny = new companyUpdateRequestModel()
            {
                comapny_id = companyId,
                company_contactPerson = personName,
                company_name = companyName,
                company_contactPersonEmail = personEmail,
                company_contactPersonContact = personPhoneNo
            };

            companyUpdateResponseModel response = new companyDetailsHelper().updateComapnyRequest(comapny);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult deleteSku(string companyId)
        {

            var comapny = new companyDeleteRequestModel()
            {
                comapny_id = companyId
            };

            companyDeleteResponseModel response = new companyDetailsHelper().deleteComapnyRequest(comapny);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult fetchSku()
        {
            string companyId = Request.Cookies["pos_user"]["company"].ToString();
            var comapny = new companyFetchRequestModel()
            {
                comapny_id = companyId,

            };

            companyFetchResponseModel response = new companyDetailsHelper().fetchComapnyRequest(comapny);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult listSku()
        {
            List<companyFetchResponseModel> response = new companyDetailsHelper().getCompanyList();
            var json = Json(response);
            json.MaxJsonLength = int.MaxValue;
            return json;
        }
        #endregion
        #region supplierInfo
        [HttpPost]
        public ActionResult addSupplier(string supplierName, string supplierAddress, string supplierPhoneNo, string supplierEmail,string supplierContactPerson,string supplierContactPersonPhone)
        {
            var supplier = new supplierAddRequestModel()
            {
                supplier_name = supplierName,
                supplier_address = supplierAddress,
                supplier_phoneNo = supplierPhoneNo,
                supplier_email = supplierEmail,
                supplier_contactPerson= supplierContactPerson,
               supplier_contactPersonPhone = supplierContactPersonPhone
            };

            supplierAddResponseModel response = new supplierDetailsHelper().addSupplierRequest(supplier);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult updateSupplier(string supplierName, string supplierAddress, string supplierPhoneNo, string supplierEmail, string supplierContactPerson, string supplierContactPersonPhone)
        {
            string supplierId = Request.Cookies["pos_user"]["company"].ToString();
            var supplier = new supplierUpdateRequestModel()
            {
                supplier_id=supplierId,
                supplier_name = supplierName,
                supplier_address = supplierAddress,
                supplier_phoneNo = supplierPhoneNo,
                supplier_email = supplierEmail,
                supplier_contactPerson = supplierContactPerson,
                supplier_contactPersonPhone = supplierContactPersonPhone
            };

            supplierUpdateResponseModel response = new supplierDetailsHelper().updateSupplierRequest(supplier);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult deleteSupplier(string supplierId)
        {

            var supplier = new supplierDeleteRequestModel()
            {
                supplier_id = supplierId
            };

            supplierDeleteResponseModel response = new supplierDetailsHelper().deleteSupplierRequest(supplier);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult fetchSupplier()
        {
            string supplierId = Request.Cookies["pos_user"]["company"].ToString();
            var supplier = new supplierFetchRequestModel()
            {
                supplier_id = supplierId,

            };

            supplierFetchResponseModel response = new supplierDetailsHelper().fetchSupplierRequest(supplier);
            var json = Json(response);
            return json;
        }
        [HttpPost]
        public ActionResult listSupplier()
        {
            List<supplierFetchResponseModel> response = new supplierDetailsHelper().getSupplierList();
            var json = Json(response);
            json.MaxJsonLength = int.MaxValue;
            return json;
        }
        #endregion


    }
}