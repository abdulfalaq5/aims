using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace HCML.Web.Providers
{
    public class ExcelHelper
    {
        public static ISheet GetSheet(string sFileExtension, FileStream stream)
        {
            ISheet sheet;
            if (sFileExtension == ".xls")
            {
                HSSFWorkbook hssfwb = new HSSFWorkbook(stream); //This will read the Excel 97-2000 formats
                sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook
            }
            else
            {
                XSSFWorkbook hssfwb = new XSSFWorkbook(stream); //This will read 2007 Excel format
                sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook
            }

            return sheet;
        }
    }
}