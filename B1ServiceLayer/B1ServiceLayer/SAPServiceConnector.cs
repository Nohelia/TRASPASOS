using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SAPB1;
using System.Text.Json;

namespace B1ServiceLayer
{

    public class SAPServiceConnector
    {
        private static string servicelayerURL = string.Empty;
        private static SboCred currentConnectionInfo = new SboCred();
        private static ServiceLayerService currentOdataService = ServiceLayerService.GetInstance();
        private static bool bConnected = false;



        public SAPServiceConnector(string serviceURL, string companyDB, string userName, string password)
        {
            Log.Logger.LogError("SAPServiceConnector: ", System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            try
            {
                servicelayerURL = serviceURL;
                currentConnectionInfo.CompanyDB = companyDB;
                currentConnectionInfo.UserName = userName;
                currentConnectionInfo.Password = password;
            }
            catch (Exception ex)
            {
                Log.Logger.LogError("SAPServiceConnector: " + ex.Message + " " + ex.StackTrace, System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            }
        }
        public bool LoginLogoutAction(bool bLogin = true)
        {
            try
            {
                if (bLogin)
                {
                    currentOdataService.InitServiceContainer(servicelayerURL);

                    if (!currentConnectionInfo.IsValid())
                    {
                        throw new Exception("Verifique los datos ");
                    }

                    string session = currentOdataService.LoginServiceLayer(currentConnectionInfo);
                    if (null != session)
                    {
                        bConnected = true;
                    }
                    else
                    {
                        bConnected = false;
                        throw new Exception("Error al conectar");
                    }
                }
                else
                {
                    bConnected = false;
                    currentOdataService.LogoutServer();
                }
            }
            catch (Exception ex)
            {
                Log.Logger.LogError("LoginLogoutAction: " + ex.Message + " " + ex.StackTrace, System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
                throw ex;
            }

            return bConnected;
        }

        public string AddNewOrder(Document order)
        {
            string strReturnBody = string.Empty;
            try
            {
                //Add this order now
                Document newRetDoc = currentOdataService.AddNewOrder(order);
                //Get request
                string strDisplayResults = string.Empty;
                string strHeaders = currentOdataService.GetRequestHeaders();
                string strResponseHeaders = currentOdataService.GetResponsetHeaders();
                if (null != newRetDoc)
                {
                    //strReturnBody = Newtonsoft.Json.JsonConvert.SerializeObject(newRetDoc, Formatting.Indented);
                    strReturnBody = newRetDoc.DocEntry.ToString();
                }
            }
            catch (Exception ex)
            {               
                Log.Logger.LogError("SAPServiceConnector-AddNewOrder: " + ex.Message + " " + ex.StackTrace, System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
                throw ex;
            }
            return strReturnBody;
        }

        public string AddNewProject(Project project)
        {
            string strReturnBody = string.Empty;
            try
            {
                //Add this order now
                Project newRetDoc = currentOdataService.AddNewProject(project);
                //Get request
                string strDisplayResults = string.Empty;
                string strHeaders = currentOdataService.GetRequestHeaders();

                string strResponseHeaders = currentOdataService.GetResponsetHeaders();
                if (null != newRetDoc)
                {
                    strReturnBody = Newtonsoft.Json.JsonConvert.SerializeObject(newRetDoc, Formatting.Indented);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strReturnBody;
        }

        public void AddNewJournalEntry(JournalEntry journalEntry)
        {
            try
            {

                JournalEntry newJournal = currentOdataService.AddNewJournal(journalEntry);
                //Get request
                string strDisplayResults = string.Empty;
                string strHeaders = currentOdataService.GetRequestHeaders();
                string strReturnBody = string.Empty;
                string strResponseHeaders = currentOdataService.GetResponsetHeaders();
                if (null != newJournal)
                {
                    strReturnBody = Newtonsoft.Json.JsonConvert.SerializeObject(newJournal, Formatting.Indented);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void AddNewJournalVoucher(ICollection<JournalEntry> journalEntry)
        {
            try
            {

                JournalEntry newJournal = currentOdataService.AddNewJournalVoucher(journalEntry);
                //Get request
                string strDisplayResults = string.Empty;
                string strHeaders = currentOdataService.GetRequestHeaders();
                string strReturnBody = string.Empty;
                string strResponseHeaders = currentOdataService.GetResponsetHeaders();
                if (null != newJournal)
                {
                    strReturnBody = Newtonsoft.Json.JsonConvert.SerializeObject(newJournal, Formatting.Indented);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }


}
