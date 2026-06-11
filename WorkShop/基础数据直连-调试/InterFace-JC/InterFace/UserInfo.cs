using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterFace
{
    public class UserInfo
    {
        private static string _work_no;
        private static int _p_lsm;
        private static string _p_name = string.Empty;
        private static int _dept_no;
        private static int _p_lever;
        private static int _ischoose;
        private static string _appkey;
        private static string _authcode;
        private static string _appcode;
        private static string _password;
        private static string _urltoken;
        private static string _urlnew;
        public static string Work_no
        {
            get
            {
                return UserInfo._work_no;
            }
            set
            {
                UserInfo._work_no = value;
            }
        }
        public static int P_lsm
        {
            get
            {
                return UserInfo._p_lsm;
            }
            set
            {
                UserInfo._p_lsm = value;
            }
        }
        public static string P_name
        {
            get
            {
                return UserInfo._p_name;
            }
            set
            {
                UserInfo._p_name = value;
            }
        }
        public static int Dept_no
        {
            get
            {
                return UserInfo._dept_no;
            }
            set
            {
                UserInfo._dept_no = value;
            }
        }
        public static int P_lever
        {
            get
            {
                return UserInfo._p_lever;
            }
            set
            {
                UserInfo._p_lever = value;
            }
        }
        public static int Ischoose
        {
            get
            {
                return UserInfo._ischoose;
            }
            set
            {
                UserInfo._ischoose = value;
            }
        }
        public static string appkey
        {
            get
            {
                return UserInfo._appkey;
            }
            set
            {
                UserInfo._appkey = value;
            }
        }
        public static string authcode
        {
            get
            {
                return UserInfo._authcode;
            }
            set
            {
                UserInfo._authcode = value;
            }
        }
        public static string appcode
        {
            get
            {
                return UserInfo._appcode;
            }
            set
            {
                UserInfo._appcode = value;
            }
        }
        public static string password
        {
            get
            {
                return UserInfo._password;
            }
            set
            {
                UserInfo._password = value;
            }
        }
        public static string urltoken
        {
            get
            {
                return UserInfo._urltoken;
            }
            set
            {
                UserInfo._urltoken = value;
            }
        }
        public static string urlnew
        {
            get
            {
                return UserInfo._urlnew;
            }
            set
            {
                UserInfo._urlnew = value;
            }
        }
        public static void SetUserInfo(DataTable dt)
        {
            UserInfo._p_lsm = Convert.ToInt32(dt.Rows[0]["P_lsm"]);
            UserInfo._p_name = Convert.ToString(dt.Rows[0]["P_name"]);
            UserInfo._dept_no = Convert.ToInt32(dt.Rows[0]["Dept_no"]);
            UserInfo._ischoose = Convert.ToInt32(dt.Rows[0]["Ischoose"]);
            UserInfo._p_lever = Convert.ToInt32(dt.Rows[0]["P_lever"]);
            UserInfo._work_no = Convert.ToString(dt.Rows[0]["Work_no"]);
            UserInfo._appkey = Convert.ToString(dt.Rows[0]["APPKEY"]);
            UserInfo._authcode = Convert.ToString(dt.Rows[0]["AUTHCODE"]);
            UserInfo._appcode = Convert.ToString(dt.Rows[0]["APPCODE"]);
            UserInfo._password = Convert.ToString(dt.Rows[0]["PASSWORD"]);
            UserInfo._urltoken = Convert.ToString(dt.Rows[0]["UrlToken"]);
            UserInfo._urlnew = Convert.ToString(dt.Rows[0]["UrlNew"]);
        }
    }
}
