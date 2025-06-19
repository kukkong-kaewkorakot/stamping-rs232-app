using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Read_txt_Tested_v1
{
    internal class ReadFunction
    {

        //Get file exist status
        public bool isFileExist(string rootFolder, string path)
        {

            try
            {
                // Ensure the directory exists
                if (!Directory.Exists(rootFolder))
                {
                    Directory.CreateDirectory(rootFolder);
                }

                // Ensure the file exists
                if (!File.Exists(path))
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("File already exists.");
                }
                return true;

            }
            catch (Exception err)
            {
                Console.WriteLine($"An error occurred: {err.Message}");
                return false;
            }

        }

        //Return content in any file as string
        public string getFileContent(string textPath)
        {
            string text = "";
            string fileType = printFromIndex(textPath, textPath.LastIndexOf(".") + 1);
            Console.WriteLine($"File Type: {fileType}");
            if (fileType == "txt")
            {
                text = getTextFileContent(textPath);
            }
            else if (fileType == "xlsx")
            {
                text = GetExcelContent(textPath);
            }
            else
            {
                text = "This file type is not support";
            }

            return text;
        }

        //Reading txt file and return content
        private string getTextFileContent(string filePath)
        {
            string content = "";
            //Reading file using StreamReader. Reads file line by line
            using (StreamReader file = new StreamReader(filePath))
            {
                int counter = 0;
                string ln;
                while ((ln = file.ReadLine()) != null)
                {
                    Console.WriteLine(ln);
                    //rtbText.Text += ln + "\r\n";
                    content += ln + "\r\n";
                    counter++;
                }
                //for debuging content in txt file
                //Console.WriteLine("--------------------------------------");
                //Console.WriteLine(content);
                //Console.WriteLine("--------------------------------------");
                file.Close();
                Console.WriteLine($"File has {counter} lines.");
            }
            return content;
        }

        //Display text from index that choose
        public string printFromIndex(string text, int index)
        {
            string print = "";
            for (int i = index; i < text.Length; i++)
            {
                print += text[i];
            }
            return print;
        }


        //Get content from excel files function
        //-----------------------------------------------------------------------------------------
        public DataTable GetDataTable(string sql, string connectionString)
        {
            DataTable dt = null;

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                /*
                 Alternative Tools If you frequently work with Excel files, consider using libraries like EPPlus or NPOI, 
                which allow you to read/write Excel files without relying on external providers like ACE.
                 */
                // for fix error
                conn.Open();
                using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                {
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        dt.Load(rdr);
                        return dt;
                    }
                }
            }
        }

        //Reading excel file and return the content 
        private string GetExcelContent(string filePath)
        {
            string fullPathToExcel = filePath; //ie C:\Temp\YourExcel.xls
            string connString = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties='Excel 12.0;HDR=yes'", fullPathToExcel);
            DataTable dt = GetDataTable("SELECT * from [SheetName$]", connString);
            string text = "";
            foreach (DataRow dr in dt.Rows)
            {
                //Do what you need to do with your data here
                text += dr + "\r\n";
            }
            return text;
        }
        //End get excel file content function
        //-----------------------------------------------------------------------------------------


        //Return array each text line from file path
        public string[] getTextList(string textPath)
        {
            //Get txt file content
            string text = getFileContent(textPath);
            //Convert text content to array
            string[] texts = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            texts = trimArray(texts, '"');
            return texts;

        }

        //Remove Char on the left and right of given string return new string
        public string[] trimArray(string[] texts, char remove)
        {
            for (int i = 0; i < texts.Length; i++)
            {
                texts[i] = texts[i].Trim(remove);
            }
            return texts;
        }


    }
}
