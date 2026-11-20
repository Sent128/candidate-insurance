namespace RedXPrint.Middlewares
{
    public static class PermissionPolicy
    {
        public const string Prefix = "PERM:";

        /// <summary>
        /// ตัวคั่นรหัสสิทธิ์แบบ "มีตัวใดตัวหนึ่งก็ผ่าน" ในชื่อ policy เช่น PERM:VIEW_WORK_ORDER|RUN_WO_STATION
        /// </summary>
        public const char AnyOfSeparator = '|';

        /// <summary>
        /// ต่อท้ายสิทธิ์ดูของโมดูลอื่นให้คนหน้าไลน์ผลิตอ่านได้ด้วย — หน้ากระดานเวิร์กโฟลว์และหน้าสถานีดึงใบสั่งผลิต
        /// สถานี สินค้า ใบสั่งขาย มาแสดง ผู้มีแค่สิทธิ์ Production Workflow เดิมได้ 403 หน้าโหลดไม่ขึ้น
        /// (รายงาน bug แจ้งเตือน 2026-11-08 ข้อ 4 · หมายเหตุข้อ 2: ดูข้อมูลที่เชื่อมกับโมดูลอื่นได้ครบ ไม่มี error)
        /// ใช้กับ action ที่หน้าเหล่านั้นอ่านเท่านั้น ไม่ใช่ ViewPolicy ทั้ง controller
        /// </summary>
        public const string OrProductionLine = "|VIEW_PROD_WORKFLOW|RUN_WO_STATION";

        public static string For(string moduleCode, PermissionAction action) => $"{Prefix}{Code(moduleCode, action)}";

        public static string Code(string moduleCode, PermissionAction action) => $"{action.ToString().ToUpperInvariant()}_{moduleCode}";
    }
}
