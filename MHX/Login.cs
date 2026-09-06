using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace MHX
{
    public partial class Form1 : Form
    {
        private string passwordFile;
        private string defaultPasswordHashAdmin;
        private string storedPasswordHash;



        public void LoginIni()
        {
            defaultPasswordHashAdmin = PasswordHelper.HashPassword("2025");

            if (!string.IsNullOrWhiteSpace(sINI.passwordAdmin))
            {
                defaultPasswordHashAdmin = sINI.passwordAdmin;
            }
            storedPasswordHash = defaultPasswordHashAdmin;
            sINI.passwordAdmin = storedPasswordHash;


            this.Text = "Login";

         //   btnLogin.Click += new EventHandler(btnLogin_Click);
         //   btnChangePassword.Click += new EventHandler(btnChangePassword_Click);
         //   btnLogout.Click += new EventHandler(btnLogout_Click);

        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
        //    procLogOut();

            this.Text = title;

        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string inputPassword = "";// txtPassword.Text;
            if (PasswordHelper.VerifyPassword(inputPassword, storedPasswordHash))
            {
                AppendTextSafe("\r\nLogin Success");
                //       chkStartBarcode.Visible = true;
                this.Text = titleAdmin;

                //   btnLogout.Enabled = true;
       //         txtPassword.Clear();
                //   this.Text = strthisAdmin;

                procLogIn();

                //      rdStartManual.Visible = true;
                //     btnExcelImport.Visible = true;

            }
            else { MessageBox.Show("Password wrong"); }


        }


        private void procLogIn()
        {
          // chkOpenwithbarcode.Visible = true;
          //  grpAdmin.Visible = true;
        }
        private void LoadPassword()
        {
            if (File.Exists(passwordFile))
            {
                var lines = File.ReadAllLines(passwordFile);
                foreach (var line in lines)
                {
                    if (line.StartsWith("PASSWORD="))
                    {
                        storedPasswordHash = line.Substring("PASSWORD=".Length);
                        return;
                    }
                }
            }
            // 파일이 없거나 PASSWORD 항목이 없을 경우 기본값 사용
            storedPasswordHash = defaultPasswordHashAdmin;
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {

            string oldPassword = "";// txtOldPassword.Text;
            string newPassword = "";// txtNewPassword.Text;
            string confirmPassword = "";// txtConfirmPassword.Text;

            // 이전 패스워드 확인
            if (!PasswordHelper.VerifyPassword(oldPassword, storedPasswordHash))
            {
                MessageBox.Show("Password Wrong");

                return;
            }

            // 새 패스워드 확인
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Password Wrong");
                return;
            }

            // 새 패스워드 암호화 후 저장
            string newPasswordHash = PasswordHelper.HashPassword(newPassword);
            //     UpdatePasswordInFile(newPasswordHash);


            storedPasswordHash = newPasswordHash;
            sINI.passwordAdmin = storedPasswordHash;

        //    txtOldPassword.Clear();
        //    txtNewPassword.Clear();
       //     txtConfirmPassword.Clear();


            AppendTextSafe("\r\n패스워드가 성공적으로 변경되었습니다.");
            //    LoadPassword();

        }





    }

    public class IniFileParser
    {
        private Dictionary<string, Dictionary<string, string>> sections = new Dictionary<string, Dictionary<string, string>>();

        public void Parse(string filePath)
        {
            string currentSection = null;
            Dictionary<string, string> currentSectionData = new Dictionary<string, string>();

            foreach (string line in File.ReadLines(filePath))
            {
                string trimmedLine = line.Trim();

                if (trimmedLine.StartsWith("[") && trimmedLine.EndsWith("]"))
                {
                    // New section found
                    currentSection = trimmedLine.Substring(1, trimmedLine.Length - 2);
                    currentSectionData = new Dictionary<string, string>();
                    sections[currentSection] = currentSectionData;
                }
                else if (!string.IsNullOrEmpty(trimmedLine) && !trimmedLine.StartsWith(";"))
                {
                    // Key-value pair found
                    int separatorIndex = trimmedLine.IndexOf('=');
                    if (separatorIndex >= 0)
                    {
                        string key = trimmedLine.Substring(0, separatorIndex).Trim();
                        string value = trimmedLine.Substring(separatorIndex + 1).Trim();
                        currentSectionData[key] = value;
                    }
                }
            }
        }

        public string GetValue(string section, string key)
        {
            if (sections.ContainsKey(section) && sections[section].ContainsKey(key))
            {
                return sections[section][key];
            }
            return null;
        }

    }

    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static bool VerifyPassword(string inputPassword, string storedHash)
        {
            string inputHash = HashPassword(inputPassword);
            return inputHash == storedHash;
        }
    }

}
