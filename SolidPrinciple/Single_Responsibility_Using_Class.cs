//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SolidPrinciple
//{
//    class Reports
//    {
//        public void GetReports()
//        {
//            Console.WriteLine("GetReports Content");
//        }
//        public void PrintReports()
//        {
//            Console.WriteLine("Print Reports");
//        }
//        public void BillReports()
//        {
//            Console.WriteLine("Bill Reports");
//        }
//    }

//    class GetReports
//    {

//        public void GetReport()
//        {
//            Console.WriteLine("Getting Reposrts Method");
//        }
//    }
//    class PrintReports
//    {
//        public void BillRepost()
//        {
//            Console.WriteLine("Getting Bill Reports");
//        }
//        public void MSWord()
//        {
//            Console.WriteLine("MSWord Print");
//        }
//        public void PDF()
//        {
//            Console.WriteLine("Pdf Print");
//        }
//    }
//    class BillReports
//    {
//         public void BillReport()
//        {
//            Console.WriteLine("Bill Report Print");
//        }
//    }
 
//internal class Single_Responsibility_Using_Class
//{
//    static void Main(string[] args)
//    {
//            Reports r=new Reports();
//            r.GetReports();
//            r.PrintReports();
//            r.BillReports();

//            Console.WriteLine("-------------------");
//            GetReports gr=new GetReports();
//            gr.GetReport();

//            Console.WriteLine("----------------------");
//            PrintReports pr=new PrintReports();
//            pr.BillRepost();
//            pr.MSWord();
//            pr.PDF();

//            Console.WriteLine("----------------------------");
//            BillReports br=new BillReports();
//            br.BillReport();
//    }
//  }
//}

