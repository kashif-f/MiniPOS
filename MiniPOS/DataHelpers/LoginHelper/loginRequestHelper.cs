using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MiniPOS.Models;
using MiniPOS.Models.LoginModel;

namespace MiniPOS.DataHelpers.LoginHelper
{
    public class loginRequestHelper
    {
        //gets username and password matches them and returns result
        public loginResponseModel userLoginRequest(loginRequestModel value)
        {
            loginResponseModel toReturn = new loginResponseModel();
            try
            {
                string username = value.login_userName;
                string password = value.login_userPassword;
                string remember = value.login_rememberMe;
                if(!String.IsNullOrEmpty(username) &&!String.IsNullOrEmpty(password) && !String.IsNullOrEmpty(remember))
                {
                    int _rememberMe = int.Parse(remember);
                    using (db_pos_miniEntities db = new db_pos_miniEntities())
                    {
                        var user = (from x in db.tbl_user where x.user_username == username select x).FirstOrDefault();
                        if (user != null)
                        {
                            if(user.user_password.Equals(password))
                            {
                                if(user.user_isActive==1)
                                {
                                    toReturn = new loginResponseModel()
                                    {
                                        login_company = user.fk_company.ToString(),
                                        login_designation = user.user_designation,
                                        login_email = user.user_email,
                                        login_id = user.user_id.ToString(),
                                        login_phoneNo = user.user_phoneNo,
                                        login_role = user.fk_role.ToString(),
                                        login_user = user.user_name.ToString()
                                    };
                                    toReturn.remarks = "Success";
                                    toReturn.resultCode = "1100";
                                }
                                else
                                {
                                    toReturn.remarks = "User is deactivated";
                                    toReturn.resultCode = "1400";
                                }
                            }
                            else
                            {
                                toReturn.remarks = "Incorrect password";
                                toReturn.resultCode = "1200";
                            }
                        }
                        else
                        {
                            toReturn.remarks = "No user with username : " + username;
                            toReturn.resultCode = "1200";
                        }

                    }
                }
                else
                {
                    toReturn.remarks = "Invalid Request";
                    toReturn.resultCode = "1600";
                }
            }
            catch(Exception ex)
            {
                toReturn.remarks = "An error occurred: " + ex.ToString();
                toReturn.resultCode = "1000";
            }
            return toReturn;
        }
    }
}