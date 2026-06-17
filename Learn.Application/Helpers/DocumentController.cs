
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.Helpers
{

    public static class DocumentController
    {
        const string _prePath = "Attachments";

        public static string GetImage(Guid ServicesCategoryID, Guid docCode,string enumVal, string fileName)
        {
            return $"{_prePath}/{enumVal}/{ServicesCategoryID}/{docCode}{Path.GetExtension(fileName)}";
        }
        public static string GetLocatedImagePath(string serverPath,string enumVal, Guid ServicesCategoryID)
        {
            string path = $"{serverPath}/wwwroot/{_prePath}/{enumVal}/{ServicesCategoryID}";
            FileManager.CheckFilePath(path);
            return path;
        }
    }
}
