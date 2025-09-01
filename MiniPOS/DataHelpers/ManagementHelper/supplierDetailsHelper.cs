using MiniPOS.Models;
using MiniPOS.Models.SupplierModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.DataHelpers.ManagementHelper
{
    public class supplierDetailsHelper
    {
        #region supplierDetails
        public supplierAddResponseModel addSupplierRequest(supplierAddRequestModel value)
        {

            supplierAddResponseModel toReturn = new supplierAddResponseModel();
            try
            {
               // string supplierId = value.supplier_id;
                string supplierName = value.supplier_name;
                string supplierAddress = value.supplier_address;
                string supplierPhoneNo = value.supplier_phoneNo;
                string supplierEmail = value.supplier_email;
                string supplierContactPerson = value.supplier_contactPerson;
                string supplierContactPersonPhone = value.supplier_contactPersonPhone;

                if (!String.IsNullOrEmpty(supplierName) && !String.IsNullOrEmpty(supplierAddress) && !String.IsNullOrEmpty(supplierPhoneNo) && !String.IsNullOrEmpty(supplierEmail) && !String.IsNullOrEmpty(supplierContactPerson) && !String.IsNullOrEmpty(supplierContactPersonPhone))
                {
                   // int _supplierId = int.Parse(supplierId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var supplier = (from x in db.tbl_supplier where x.supplier_name ==  supplierName select x).FirstOrDefault();
                        if (supplier == null)
                        {
                            tbl_supplier supplierAdd = new tbl_supplier()
                            {
                                supplier_name = supplierName,
                                supplier_address = supplierAddress,
                                supplier_phoneNo = supplierPhoneNo,
                                supplier_email = supplierEmail,
                                supplier_contactPerson = supplierContactPerson,
                                supplier_contactPersonPhone = supplierContactPersonPhone
                            };
                            db.tbl_supplier.Add(supplierAdd);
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
        public List<supplierFetchResponseModel> getSupplierList()
        {
            List<supplierFetchResponseModel> toReturn = new List<supplierFetchResponseModel>();

            try
            {
                using (db_pos_miniEntities db = new db_pos_miniEntities())
                {
                    var data = (from x in db.tbl_supplier select x).ToList();
                    if (data.Count > 0)
                    {
                        toReturn = data.Select(x => new supplierFetchResponseModel
                        {
                            supplier_id = x.supplier_id.ToString(),
                            supplier_name = x.supplier_name.ToString(),
                            supplier_address = x.supplier_address.ToString(),
                            supplier_email = x.supplier_email.ToString(),
                            supplier_phoneNo = x.supplier_phoneNo.ToString(),
                            supplier_contactPerson = x.supplier_contactPerson.ToString(),
                            supplier_contactPersonPhone = x.supplier_contactPersonPhone.ToString(),
                            remarks = "Success",
                            resultCode = "1100"

                        }).ToList();
                    }
                    else
                    {
                        toReturn.Add(new supplierFetchResponseModel() { remarks = "No record exists", resultCode = "1600" });
                    }

                }

            }
            catch (Exception ex)
            {
                toReturn.Add(new supplierFetchResponseModel() { remarks = "An error occurred: " + ex.ToString(), resultCode = "1000" });

            }

            return toReturn;
        }
        public supplierUpdateResponseModel updateSupplierRequest(supplierUpdateRequestModel value)
        {

            supplierUpdateResponseModel toReturn = new supplierUpdateResponseModel();
            try
            {
                string supplierId = value.supplier_id;

                string supplierName = value.supplier_name;
                string supplierAddress = value.supplier_address;
                string supplierPhoneNo = value.supplier_phoneNo;
                string supplierEmail = value.supplier_email;
                string supplierContactPerson = value.supplier_contactPerson;
                string supplierContactPersonPhone = value.supplier_contactPersonPhone;

                if (!String.IsNullOrEmpty(supplierId))
                {
                    int _supplierId = int.Parse(supplierId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var supplier = (from x in db.tbl_supplier where x.supplier_id == _supplierId select x).FirstOrDefault();
                        if (supplier != null)
                        {
                            supplier.supplier_name = supplierName;
                            supplier.supplier_email = supplierEmail;
                            supplier.supplier_phoneNo = supplierPhoneNo;
                            supplier.supplier_address = supplierAddress;
                            supplier.supplier_contactPerson = supplierContactPerson;
                            supplier.supplier_contactPersonPhone = supplierContactPersonPhone;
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
        public supplierDeleteResponseModel deleteSupplierRequest(supplierDeleteRequestModel value)
        {

            supplierDeleteResponseModel toReturn = new supplierDeleteResponseModel();
            try
            {
                string supplierId = value.supplier_id.ToString();


                if (!String.IsNullOrEmpty(supplierId))
                {

                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        int _supplierId = int.Parse(supplierId);
                        var supplier = (from x in db.tbl_supplier where x.supplier_id == _supplierId select x).FirstOrDefault();
                        if (supplier != null)
                        {
                            db.tbl_supplier.Remove(supplier);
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
        public supplierFetchResponseModel fetchSupplierRequest(supplierFetchRequestModel value)
        {

            supplierFetchResponseModel toReturn = new supplierFetchResponseModel();
            try
            {
                string supplierId = value.supplier_id;


                if (!String.IsNullOrEmpty(supplierId))
                {
                    int _supplierId = int.Parse(supplierId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var supplier = (from x in db.tbl_supplier where x.supplier_id == _supplierId select x).FirstOrDefault();
                        if (supplier != null)
                        {
                            toReturn = new supplierFetchResponseModel()
                            {
                                supplier_name = supplier.supplier_name,
                                supplier_address = supplier.supplier_address,
                                supplier_email = supplier.supplier_email,
                                supplier_phoneNo = supplier.supplier_phoneNo,
                                supplier_contactPersonPhone = supplier.supplier_contactPersonPhone,
                                supplier_contactPerson = supplier.supplier_contactPerson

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