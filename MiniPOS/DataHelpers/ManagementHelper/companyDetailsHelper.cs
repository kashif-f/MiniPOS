using MiniPOS.Models;
using MiniPOS.Models.BrandModel;
using MiniPOS.Models.CompanyModel;
using MiniPOS.Models.MailingModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MiniPOS.DataHelpers.ManagementHelper
{
    public class companyDetailsHelper
    {
        #region comapnyDetails
        public companyAddResponseModel addComapnyRequest(companyAddRequestModel value)
        {

            companyAddResponseModel toReturn = new companyAddResponseModel();
            try
            {

                string contactperson = value.company_contactPerson;
                string contactpersoncontact = value.company_contactPersonContact;
                string contactpersonEmail = value.company_contactPersonEmail;
                string companyname = value.company_name;

                if (!String.IsNullOrEmpty(companyname) && !String.IsNullOrEmpty(contactperson) && !String.IsNullOrEmpty(contactpersonEmail) && !String.IsNullOrEmpty(contactpersoncontact))
                {

                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var company = (from x in db.tbl_company where x.company_name == companyname select x).FirstOrDefault();
                        if (company == null)
                        {
                            tbl_company comapnyAdd = new tbl_company()
                            {
                                comapny_contactPerson = contactperson,
                                company_name = companyname,
                                comapny_contactPersonEmail = contactpersonEmail,
                                comapny_contactPersonContact = contactpersoncontact
                            };
                            db.tbl_company.Add(comapnyAdd);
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
        public List<companyFetchResponseModel> getCompanyList()
        {
            List<companyFetchResponseModel> toReturn = new List<companyFetchResponseModel>();

            try
            {
                using (db_pos_miniEntities db = new db_pos_miniEntities())
                {
                    var data = (from x in db.tbl_company select x).ToList();
                    if (data.Count > 0)
                    {
                        toReturn = data.Select(x => new companyFetchResponseModel
                        {
                            comapny_id = x.company_id.ToString(),
                            company_contactPerson = x.comapny_contactPerson.ToString(),
                            company_name = x.company_name.ToString(),
                            company_contactPersonContact = x.comapny_contactPersonContact.ToString(),
                            company_contactPersonEmail = x.comapny_contactPersonEmail.ToString(),
                            remarks = "Success",
                            resultCode = "1100"

                        }).ToList();
                    }
                    else
                    {
                        toReturn.Add(new companyFetchResponseModel() { remarks = "No record exists", resultCode = "1600" });
                    }

                }

            }
            catch (Exception ex)
            {
                toReturn.Add(new companyFetchResponseModel() { remarks = "An error occurred: " + ex.ToString(), resultCode = "1000" });

            }

            return toReturn;
        }
        public companyUpdateResponseModel updateComapnyRequest(companyUpdateRequestModel value)
        {

            companyUpdateResponseModel toReturn = new companyUpdateResponseModel();
            try
            {
                string companyid = value.comapny_id;

                string contactperson = value.company_contactPerson;
                string contactpersoncontact = value.company_contactPersonContact;
                string contactpersonEmail = value.company_contactPersonEmail;
                string companyname = value.company_name;

                if (!String.IsNullOrEmpty(companyid))
                {
                    int _companyId = int.Parse(companyid);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var company = (from x in db.tbl_company where x.company_id == _companyId select x).FirstOrDefault();
                        if (company != null)
                        {
                            company.comapny_contactPerson = contactperson;
                            company.company_name = companyname;
                            company.comapny_contactPersonEmail = contactpersonEmail;
                            company.comapny_contactPersonContact = contactpersoncontact;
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
        public companyDeleteResponseModel deleteComapnyRequest(companyDeleteRequestModel value)
        {

            companyDeleteResponseModel toReturn = new companyDeleteResponseModel();
            try
            {
                string companyid = value.comapny_id.ToString();


                if (!String.IsNullOrEmpty(companyid))
                {

                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        int _companyId = int.Parse(companyid);
                        var company = (from x in db.tbl_company where x.company_id == _companyId select x).FirstOrDefault();
                        if (company != null)
                        {
                            db.tbl_company.Remove(company);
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
        public companyFetchResponseModel fetchComapnyRequest(companyFetchRequestModel value)
        {

            companyFetchResponseModel toReturn = new companyFetchResponseModel();
            try
            {
                string companyid = value.comapny_id;


                if (!String.IsNullOrEmpty(companyid))
                {
                    int _companyId = int.Parse(companyid);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var company = (from x in db.tbl_company where x.company_id == _companyId select x).FirstOrDefault();
                        if (company != null)
                        {
                            toReturn = new companyFetchResponseModel()
                            {
                                company_contactPerson = company.comapny_contactPerson,
                                company_contactPersonContact = company.comapny_contactPersonContact,
                                company_contactPersonEmail = company.comapny_contactPersonEmail,
                                company_name = company.company_name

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
        #region Mailing details
        public mailingUpdateResponseModel updateMailingRequest(mailingUpdateRequestModel value)
        {

            mailingUpdateResponseModel toReturn = new mailingUpdateResponseModel();
            try
            {
                string mailingPhone = value.mailing_phoneNo;
                string mailingEmail = value.mailing_email;
                string mailingAddress = value.mailing_address;
                string comapnyId = value.comapny_id;


                if (!String.IsNullOrEmpty(comapnyId))
                {
                    int _comapnyId = int.Parse(comapnyId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var mailing = (from x in db.tbl_mailingdetails where x.fk_company == _comapnyId select x).FirstOrDefault();
                        if (mailing != null)
                        {
                            mailing.mailing_phoneNo = mailingPhone;
                            mailing.mailing_email = mailingEmail;
                            mailing.mailing_address = mailingAddress;
                            mailing.mailing_datetime = DateTime.UtcNow.AddHours(5);
                            db.SaveChanges();
                            
                        }
                        else
                        {
                            tbl_mailingdetails _addMailing = new tbl_mailingdetails()
                            {
                                fk_company = _comapnyId,
                                mailing_address = mailingAddress,
                                mailing_datetime = DateTime.UtcNow.AddHours(5),
                                mailing_email = mailingEmail,
                                mailing_phoneNo = mailingPhone
                            };
                            db.tbl_mailingdetails.Add(_addMailing);
                            db.SaveChanges();
                        }
                        toReturn.remarks = "Success";
                        toReturn.resultCode = "1100";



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
        public mailingFetchResponseModel fetchMailingRequest(mailingFetchRequestModel value)
        {

            mailingFetchResponseModel toReturn = new mailingFetchResponseModel();
            try
            {

                string companyId = value.comapny_id;


                if (!String.IsNullOrEmpty(companyId))
                {
                    int _companyId = int.Parse(companyId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var mailing = (from x in db.tbl_mailingdetails where x.fk_company == _companyId select x).FirstOrDefault();
                        if (mailing != null)
                        {
                            toReturn = new mailingFetchResponseModel()
                            {
                                mailing_phoneNo = mailing.mailing_phoneNo,
                                mailing_address = mailing.mailing_address,
                                mailing_email = mailing.mailing_email,
                            };
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "Mailing details not found";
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
        #region Comapny Logo
        public logoFetchResponseModel fetchLogoRequest(logoFetchRequestModel value)
       {

            logoFetchResponseModel toReturn = new logoFetchResponseModel();
            try
            {
                string companyId = value.comapny_id;


                if (!String.IsNullOrEmpty(companyId))
                {
                    int _companyId = int.Parse(companyId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var logo = (from x in db.tbl_logo where x.fk_company == _companyId select x).FirstOrDefault();

                        if (logo != null)
                        {
                            toReturn = new logoFetchResponseModel()
                            {
                                logo_data=logo.logo_data,
                                logo_ext=logo.logo_ext,
                                logo_size=logo.logo_size
                            };
                            toReturn.remarks = "Success";
                            toReturn.resultCode = "1100";

                        }
                        else
                        {
                            toReturn.remarks = "Logo does not exists";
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
        public logoUpdateResponseModel updateLogoRequest(logoUpdateRequestModel value)
        {

            logoUpdateResponseModel toReturn = new logoUpdateResponseModel();
            try
            {
                string companyId = value.company_id;

                string logoData = value.logo_data;
                string logoExt = value.logo_ext;
                string logoSize = value.logo_size;
                

                if (!String.IsNullOrEmpty(companyId))
                {
                    int _companyId = int.Parse(companyId);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var logo = (from x in db.tbl_logo where x.fk_company == _companyId select x).FirstOrDefault();
                        if (logo != null)
                        {
                            logo.logo_data = logoData;
                            logo.logo_ext = logoExt;
                            logo.logo_size = logoSize;
                            logo.logo_datetime = DateTime.UtcNow.AddHours(5);
                            db.SaveChanges();

                        }
                        else
                        {
                            logo = new tbl_logo()
                            {
                                fk_company = _companyId,
                                logo_data = logoData,
                                logo_datetime = DateTime.UtcNow.AddHours(5),
                                logo_ext = logoExt,
                                logo_size = logoSize
                            };
                            db.tbl_logo.Add(logo);
                            db.SaveChanges();
                        }
                        
                        toReturn.remarks = "Success";
                        toReturn.resultCode = "1100";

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

