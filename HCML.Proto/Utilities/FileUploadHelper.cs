using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Serilog;

namespace HCML.Utility
{
    public sealed class FileUploadHelper
    {
        private ILogger logger;
        public FileUploadHelper()
        {
            logger = Log.ForContext<FileUploadHelper>();
        }
        public async Task<string> SaveFileAsync(Stream file, string pathToUplaod, string filename)
        {
            string imageUrl = string.Empty;
            try
            {
                if (!Directory.Exists(pathToUplaod))
                    System.IO.Directory.CreateDirectory(pathToUplaod);//Create Path of not exists

                string pathwithfileName = Path.Combine( pathToUplaod , filename);
                using (var fileStream = new FileStream(pathwithfileName, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
                imageUrl = pathwithfileName;
            }
            catch (Exception e)
            {
                logger.Error(e,e.Message);
            }
            return imageUrl;
        }

        /// <summary>
        /// Save a file into Server disk specified by pathToUpload parameter.
        /// </summary>
        /// <param name="file">Stream of the file.</param>
        /// <param name="pathToUplaod">Path to save the file.</param>
        /// <param name="filename">New name of the file.</param>
        /// <returns>Complete disk path of the file.</returns>
        public string SaveFile(Stream file, string pathToUplaod, string filename)
        {
            string imageUrl = string.Empty;
            try
            {
                string currentfolder  = Directory.GetCurrentDirectory();
                string pathwithfileName= Path.Combine( pathToUplaod, filename);
                if (!Directory.Exists(pathToUplaod))
                    Directory.CreateDirectory(pathToUplaod);
                using (var fileStream = new FileStream(pathwithfileName, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                imageUrl = pathwithfileName;
            }
            catch (Exception e)
            {
                logger.Error(e,e.Message);
            }
            
            return imageUrl;
        }

        public string GetFileName(string fileName, bool BuildUniqeName=true)
        {
            string outfileName = string.Empty;
            try
            {
                //string strFileName = file.FileName.Substring(
                //    file.FileName.LastIndexOf("\\"))
                //    .Replace("\\", string.Empty);
                string strFileName = fileName;
                string fileExtension = GetFileExtension(fileName);
                if (BuildUniqeName)
                {
                    string strUniqName = GetUniqueName("file");
                    outfileName = strUniqName + fileExtension;
                }
                else
                {
                    outfileName = strFileName;
                }
            }
            catch (Exception e)
            {
                logger.Error(e,e.Message);
            }
            
            return outfileName;
        }
        private string GetUniqueName(string preFix)
        {
            try
            {
                string uName = preFix + DateTime.Now.ToString()
                    .Replace("/", "-")
                    .Replace(":", "-")
                    .Replace(" ", string.Empty)
                    .Replace("PM", string.Empty)
                    .Replace("AM", string.Empty)+Guid.NewGuid().ToString();
                return uName;
            }
            catch (Exception e)
            {
                logger.Error(e,e.Message);
                throw;
            }
        }
        public string GetFileExtension(string fileName)
        {
            try
            {
                string fileExtension;
                fileExtension = (fileName != null) ?
                    fileName.Substring(fileName.LastIndexOf('.')).ToLower()
                    : string.Empty;
                return fileExtension;
            }
            catch (Exception e)
            {
                logger.Error(e,e.Message);
                throw;
            }
        }

        public string GetContentType(string path)
        {
            try
            {
                var types = GetMimeTypes();
                var ext = Path.GetExtension(path).ToLowerInvariant();
                return types[ext];
            }
            catch (Exception e)
            {
                logger.Error(e,e.Message);
            }
            return String.Empty;
         
        }

        private Dictionary<string, string> GetMimeTypes()
        {
            return new Dictionary<string, string>
            {
                {".txt", "text/plain"},
                {".pdf", "application/pdf"},
                {".doc", "application/vnd.ms-word"},
                {".ods", "application/vnd.ms-word"},
                {".docx", "application/vnd.ms-word"},
                {".xls", "application/vnd.ms-excel"},
                {".xlsx", "application/vnd.openxmlformatsofficedocument.spreadsheetml.sheet"},
                {".png", "image/png"},
                {".jpg", "image/jpeg"},
                {".jpeg", "image/jpeg"},
                {".gif", "image/gif"},
                {".csv", "text/csv"}
            };
        }

        public bool DeleteFile(string filepath)
        {
            try
            {
                File.Delete(filepath);
                return true;
            }
            catch (Exception e)
            {
                logger.Error(e, e.Message);

            }
                return false;
            
        }
    }
}
