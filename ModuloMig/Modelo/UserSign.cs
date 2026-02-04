using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModuloMig.Modelo
{

    public class Session
    {
        public static string LogonName { get; set; }
        public static string EmpId { get; set; }
        public static int TypeAut { get; set; } = 1;  
        public static int Sucursal { get; set; }      
        public static int Status { get; set; } = 1;
        public static bool MTY_Access { get; set; }
        public static bool QRO_Access { get; set; }
        public static bool TIJ_Access { get; set; }

        
        public static bool HasAccessToPlant(int plant)
        {
            if (plant == 0)
                return true;

            if (plant == Sucursal)
                return true;

            switch (plant)
            {
                case 1: return MTY_Access;
                case 2: return QRO_Access;
                case 3: return TIJ_Access;
                default: return false;
            }
        }


        public static string GetPlantName(int plant)
        {
            switch (plant)
            {
                case 0: return "TODAS";
                case 1: return "MTY";
                case 2: return "QRO";
                case 3: return "TIJ";
                default: return "DESCONOCIDA";
            }
        }
        public static void Clear()
        {
            LogonName = null;
            EmpId = null;
            TypeAut = 1;
            Sucursal = 0;
            Status = 1;
            MTY_Access = false;
            QRO_Access = false;
            TIJ_Access = false;
        }
    }
}
