using Read_txt_Tested_v1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TemporarySystem_v1
{
    internal class DataFunction
    {


        public int findIndexData(string startSEQ, string[] lists)
        {
            bool found = false;
            if (lists != null)
            {
                for (int i = 0; i < lists.Length; i++)
                {
                    found = startSEQ == lists[i].Substring(0, 4); //lists[i].Contains(startSEQ);
                    if (found == true) { return i; }
                }
            }
            else
            {
                MessageBox.Show("Please Select Text Files","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            return -1; // Return -1 to indicate there is no start HMMT seq no.
        }

        public int findAbnormalDataDigit(string[] dataLists)
        {
            int foundAbnomalIndex = -1;
            //Datalists is null when press start sending button before select text file 
            if (dataLists == null)
            {
                return -1;  // Return -1 to indicate an error
            }
            try
            {
                //check daat in text file
                for (int i = 0; i < dataLists.Length; i++)
                {
                    //Check length of data condition
                    if (dataLists[i].Length != 29)
                    {
                        foundAbnomalIndex = i;
                        return foundAbnomalIndex; // Return the index of the abnormal data
                    }
                }
            }
            catch (Exception e) {
                // Log the exception for debugging purposes
                Console.WriteLine($"An exception occurred: {e.Message}");
            }
            return -1;

        }

        public string[] updateReqLists(string[] reqLists,string receiveData)
        {
            // save off first element
            string last = reqLists[reqLists.Length - 1];          

            // shift right
            for (int index = reqLists.Length - 2; index >= 0; index--)
                reqLists[index + 1] = reqLists[index];

            // wrap last element into first slot
            reqLists[0] = receiveData;

            foreach (string req in reqLists) { 
                Console.Write(req + " ");
            }
            Console.WriteLine();
            return reqLists; 
        }
    }
}
