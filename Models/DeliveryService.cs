using System;

namespace IT_t4_v8.Models
{
    public class DeliveryService : IDeliveryService
    {
        private const int RestockAmount = 10;

        public void Restock(Store store)
        {
            store.Restock(RestockAmount);
            System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:T}] РЎР»СѓР¶Р±Р° РґРѕСЃС‚Р°РІРєРё РїРѕРїРѕР»РЅРёР»Р° РјР°РіР°Р·РёРЅ '{store.Name}' РЅР° {RestockAmount} РµРґ.");
        }
    }
}