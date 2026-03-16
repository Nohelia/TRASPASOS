using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SAPB1;

namespace B1ServiceLayer
{
    class Program
    {
        private static string serviceURL = string.Empty;
        private static SboCred currentConnectionInfo = new SboCred();
        private static ServiceLayerService currentOdataService = ServiceLayerService.GetInstance();
        private static bool bConnected = false;
        static void Main(string[] args)
        {
            //LPSQL10.ad.getsap.com
             string serviceURL = "https://hanalp100:50000/b1s/v2/";
            //string serviceURL = "https://LPSQL10.ad.getsap.com:50000/b1s/v2/";
            //string companyDB = "PWCSRL_QAS";
            //string userName = "manager26";
            //string password = "12345";
            string companyDB = "LBC_PROD_DEV";
            string userName = "manager26";
            string password = "12345";
            bool bConnected = false;

            SAPServiceConnector sAPServiceConnector = new SAPServiceConnector(serviceURL, companyDB, userName, password);
            bConnected = sAPServiceConnector.LoginLogoutAction(!bConnected);

            if (!bConnected) return;

            #region ORDER
            Document oSalesOrder = new Document();
            oSalesOrder.CardCode = "CGI-0003";
            oSalesOrder.CardName = "FEDERACION REGIONAL DE COOPERATIVAS MINERAS AURIFERAS R.L.";
            String CURR = "BS";
            String Account = "11301002";

            oSalesOrder.DocCurrency = CURR;
            oSalesOrder.DocType = SAPB1.BoDocumentTypes.DDocument_Items;
            oSalesOrder.DocDate = DateTime.Today;
            oSalesOrder.DocDueDate = DateTime.Today;
            oSalesOrder.SalesPersonCode = -1;
            oSalesOrder.Comments = "[Service Layer]";
            oSalesOrder.DocTotal = 2000;
            oSalesOrder.Rounding = BoYesNoEnum.TNO;
            oSalesOrder.RoundingDiffAmount = 0;
            DocumentLine documentLine = new DocumentLine();
            //documentLine.CostingCode = "ASU";
            //documentLine.CostingCode2 = "ASS-Assu";
            //documentLine.AccountCode = Account;
            documentLine.ItemCode = "AF13MQ";
            documentLine.Quantity = 1;
            documentLine.TaxCode = "AF13MQ";
            //documentLine.ProjectCode = "A06791";
            documentLine.PriceAfterVAT = 2000;            
            oSalesOrder.DocumentLines.Add(documentLine);

            oSalesOrder.DocObjectCode = BoObjectTypes.OOrders;

            sAPServiceConnector.AddNewOrder(oSalesOrder);
            #endregion

            #region PROJECT

            //Project project = new Project();
            //project.Code = "NX1A";
            //project.Name = "NX1A";
            //project.U_PRJCODE = "NX1A";
            //project.U_OTID = 9999;
            //sAPServiceConnector.AddNewProject(project);
            #endregion

            #region JOURNALVOUCHER

            //ICollection<JournalEntry> journalEntries =new List<JournalEntry>(); 
            //JournalEntry journalEntry = new JournalEntry();
            //journalEntry.ReferenceDate = DateTimeOffset.Parse("2025-03-16");
            //journalEntry.DueDate = DateTimeOffset.Parse("2025-03-16");
            //journalEntry.TaxDate = DateTimeOffset.Parse("2025-03-16");
            //journalEntry.Memo = "Asiento Provisional 2";

           
            //ObservableCollection<JournalEntryLine> journalEntryLines = new ObservableCollection<JournalEntryLine>();
            //JournalEntryLine journalEntryLine;
            //journalEntryLine = new JournalEntryLine();
            //journalEntryLine.AccountCode = "114101";
            //journalEntryLine.Debit = 1000;
            //journalEntryLine.Credit = 0;
            //journalEntryLine.LineMemo = "Débito en cuenta contable";
            //journalEntryLines.Add(journalEntryLine);
            //journalEntryLine = new JournalEntryLine();
            //journalEntryLine.AccountCode = "114101";
            //journalEntryLine.Debit = 0;
            //journalEntryLine.Credit = 1000;
            //journalEntryLine.LineMemo = "Débito en cuenta contable";
            //journalEntryLines.Add(journalEntryLine);
           
            //journalEntry.JournalEntryLines = journalEntryLines;
            //journalEntries.Add(journalEntry);
            //sAPServiceConnector.AddNewJournalVoucher(journalEntries);
            #endregion

        }


    }
}
