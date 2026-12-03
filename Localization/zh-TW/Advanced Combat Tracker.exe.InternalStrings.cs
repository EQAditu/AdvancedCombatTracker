
using System;
using System.Windows.Forms;
using Advanced_Combat_Tracker;
using System.Reflection;

[assembly: AssemblyTitle("ActLocalization-InternalStrings zh-TW")]
[assembly: AssemblyDescription("Traditional Chinese (Taiwan) ACT internal strings.")]
[assembly: AssemblyVersion("288.0.0.0")]

namespace ActLocalization
{
	public class InternalStrings
#if XMLINCLUDED
#else
	: IActPluginV1  // Disabled if part of the ActLocalization csproj
#endif
	{
		public void InitPlugin(TabPage pluginScreenSpace, Label pluginStatusText)
		{
			EditLocalizations();
			pluginStatusText.Text = "Plugin Started";
			pluginScreenSpace.Parent.Controls.Remove(pluginScreenSpace);
		}
		internal static bool TryEditLocalization(string Key, string Value)
		{
			if (ActGlobals.ActLocalization.LocalizationStrings.ContainsKey(Key))
			{
				ActGlobals.ActLocalization.LocalizationStrings[Key].DisplayedText = Value;
				return true;
			}
			ActGlobals.oFormActMain.WriteDebugLog(String.Format("Localization key ({0}) does not exist.", Key));
			return false;
		}
		internal static void EditLocalizations()
		{
			TryEditLocalization("btnFeedbackSubmit-Text2", "請重新啟動後再送出更多意見。"); // 
			TryEditLocalization("contextMenu-gridAppend", "附加「, {0}」"); // 
			TryEditLocalization("contextMenu-gridAppendLine", "附加「<換行>\n{0}」"); // 
			TryEditLocalization("contextMenu-gridCopy", "複製「{0}」"); // 
			TryEditLocalization("exportFormattingDesc-critheal%", "治療暴擊的百分比。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-critheals", "治療暴擊的次數。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-crithit%", "傷害攻擊暴擊的百分比。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-crithits", "傷害攻擊暴擊的次數。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-cures", "這個戰鬥單位淨化或驅散的總次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-custom", "附加前，請先在上方的文字方塊輸入自訂文字。"); // 
			TryEditLocalization("exportFormattingDesc-damage", "對其他戰鬥單位造成的傷害量，包含自動攻擊、魔法、技能等。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-damage%", "這個值代表本場戰鬥中，在所有隊友造成的總傷害裡所佔的百分比。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-damagetaken", "這個戰鬥單位承受的總傷害量。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-deaths", "這個角色被其他人擊倒的總次數。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-dps", "戰鬥單位的總傷害除以其個人持續時間，格式為 12.34"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-DPS", "戰鬥單位的總傷害除以其個人持續時間，格式為 12"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-duration", "戰鬥單位或戰鬥的持續時間，顯示為 mm:ss"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-DURATION", "戰鬥單位或戰鬥的持續時間，以整數秒顯示。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-extdps", "戰鬥單位的總傷害除以整場戰鬥的持續時間，格式為 12.34 -- 比 DPS 更常用"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-EXTDPS", "戰鬥單位的總傷害除以整場戰鬥的持續時間，格式為 12 -- 比 DPS 更常用"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-exthps", "戰鬥單位的總治療量除以整場戰鬥的持續時間，格式為 12.34"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-EXTHPS", "戰鬥單位的總治療量除以整場戰鬥的持續時間，格式為 12"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-healed", "這個戰鬥單位發出的所有治療、護盾等效果的數值總和。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-healed%", "這個值代表本場戰鬥中，在所有隊友治療量裡所佔的百分比。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-heals", "這個戰鬥單位的治療總次數。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-healstaken", "這個戰鬥單位受到的總治療量。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-hitfailed", "未命中以外的各種攻擊失敗，包含抵抗、反射、格擋、閃避等。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-hits", "造成傷害的攻擊次數，例如一次成功造成傷害的魔法。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-kills", "這個角色完成最後一擊的總次數。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-maxheal", "單次最高治療量，格式為 [戰鬥單位-]技能名稱-治療量"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-MAXHEAL", "單次最高治療量，格式為 [戰鬥單位-]治療量"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-maxhealward", "單次最高治療／護盾量，格式為 [戰鬥單位-]技能名稱-治療量"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-MAXHEALWARD", "單次最高治療／護盾量，格式為 [戰鬥單位-]治療量"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-maxhit", "單次最高傷害，格式為 [戰鬥單位-]技能名稱-傷害量"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-MAXHIT", "單次最高傷害，格式為 [戰鬥單位-]傷害量"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-misses", "產生未命中訊息的自動攻擊或技能次數。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-name", "戰鬥單位的名稱。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME", "戰鬥單位的名稱，依冒號後的數字縮短，例如：\"NAME:5\""); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME10", "戰鬥單位的名稱，最多顯示 10 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME11", "戰鬥單位的名稱，最多顯示 11 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME12", "戰鬥單位的名稱，最多顯示 12 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME13", "戰鬥單位的名稱，最多顯示 13 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME14", "戰鬥單位的名稱，最多顯示 14 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME15", "戰鬥單位的名稱，最多顯示 15 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME3", "戰鬥單位的名稱，最多顯示 3 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME4", "戰鬥單位的名稱，最多顯示 4 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME5", "戰鬥單位的名稱，最多顯示 5 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME6", "戰鬥單位的名稱，最多顯示 6 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME7", "戰鬥單位的名稱，最多顯示 7 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME8", "戰鬥單位的名稱，最多顯示 8 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-NAME9", "戰鬥單位的名稱，最多顯示 9 個字元。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-newline", "這個元素之後的格式會換到新的一行。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-powerdrain", "這個戰鬥單位從其他人身上吸取的能量。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-powerheal", "這個戰鬥單位為其他人恢復的能量。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-swings", "攻擊嘗試的次數，包含所有自動攻擊或技能，也包含被抵抗而沒有造成傷害的技能。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-tab", "這個元素之後的格式會以相對欄位方式排列。（格式範例無法正確顯示這個效果）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-threatdelta", "以零為基準的直接仇恨輸出量。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-threatstr", "直接仇恨輸出的增加／減少量。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-title", "已結束戰鬥的標題。只能用在隊友格式中。"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-tohit", "命中次數佔攻擊次數的百分比，格式為 12.34"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingDesc-TOHIT", "命中次數佔攻擊次數的百分比，格式為 12"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-critheal%", "治療暴擊率"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-critheals", "治療暴擊次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-crithit%", "暴擊率"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-crithits", "暴擊次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-cures", "淨化或驅散次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-custom", "自訂文字"); // 
			TryEditLocalization("exportFormattingLabel-damage", "傷害"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-damage%", "傷害 %"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-damagetaken", "承受傷害"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-deaths", "死亡次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-DPS", "簡短 DPS"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-duration", "持續時間"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-DURATION", "簡短持續時間"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-extdps", "戰鬥 DPS"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-EXTDPS", "簡短戰鬥 DPS"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-exthps", "戰鬥 HPS"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-EXTHPS", "簡短戰鬥 HPS"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-healed", "治療量"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-healed%", "治療量 %"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-heals", "治療次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-healstaken", "受到治療"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-hitfailed", "其他迴避"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-hits", "命中次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-kills", "最後一擊次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-maxheal", "最高治療"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-MAXHEAL", "簡短最高治療"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-maxhealward", "最高治療／護盾"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-MAXHEALWARD", "簡短最高治療／護盾"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-maxhit", "最高傷害"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-MAXHIT", "簡短最高傷害"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-misses", "未命中次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-name", "名稱"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME", "簡短名稱"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME10", "名稱（10 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME11", "名稱（11 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME12", "名稱（12 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME13", "名稱（13 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME14", "名稱（14 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME15", "名稱（15 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME3", "名稱（3 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME4", "名稱（4 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME5", "名稱（5 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME6", "名稱（6 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME7", "名稱（7 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME8", "名稱（8 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-NAME9", "名稱（9 字元）"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-newline", "換行"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-powerdrain", "能量吸取"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-powerheal", "能量恢復"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-swings", "攻擊次數"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-tab", "定位字元"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-threatdelta", "仇恨差值"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-threatstr", "仇恨增加／減少"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-title", "戰鬥標題"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-tohit", "命中率 %"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("exportFormattingLabel-TOHIT", "簡短命中率 %"); // DEPRECATED: Only old plugins use this.
			TryEditLocalization("fileDialogFilter-actExport", "ACT 二進位檔 (*.act)|*.act"); // 
			TryEditLocalization("fileDialogFilter-exportHtml", "HTML 檔 (*.html)|*.html"); // 
			TryEditLocalization("fileDialogFilter-gameLogs", "遊戲日誌檔|{0}|文字檔 (*.txt)|*.txt|日誌檔 (*.log)|*.log|所有檔案 (*.*)|*.*"); // 
			TryEditLocalization("fileDialogFilter-plugins", "所有插件類型|*.exe;*.dll;*.cs;*.vb;|動態連結程式庫 (*.dll)|*.dll|C# 原始碼檔 (*.cs)|*.cs|Visual Basic.NET 原始碼檔 (*.vb)|*.vb"); // 
			TryEditLocalization("fileDialogFilter-saveGraph", "PNG 圖片 (*.png)|*.png"); // 
			TryEditLocalization("fileDialogFilter-saveTableImage", "PNG 圖片 (*.png)|*.png"); // 
			TryEditLocalization("fileDialogFilter-triggerSound", "WAV 音效檔 (*.wav)|*.wav"); // 
			TryEditLocalization("fileDialogFilter-xml", "XML 檔 (*.xml)|*.xml"); // 
			TryEditLocalization("fileDialogTitle-actExport", "將戰鬥匯出為資料檔"); // 
			TryEditLocalization("fileDialogTitle-exportHtml", "將戰鬥匯出為 HTML"); // 
			TryEditLocalization("fileDialogTitle-importHistoryNoLogMatch", "開啟包含 {0} {1} 到 {2} {3} 的日誌檔"); // Date range (to)
			TryEditLocalization("fileDialogTitle-importSettingsXml", "從 XML 匯入設定"); // 
			TryEditLocalization("fileDialogTitle-saveGraph", "另存圖表..."); // 
			TryEditLocalization("fileDialogTitle-saveScreenshot", "儲存 ACT 視窗截圖..."); // 
			TryEditLocalization("fileDialogTitle-saveTableImage", "另存圖表..."); // 
			TryEditLocalization("fileDialogTitle-xmlEncounter", "將戰鬥匯出為 XML"); // 
			TryEditLocalization("graphAdv-toolTip", "+{0}（{1} 秒平均）"); // sec = second
			TryEditLocalization("graphAttackTypes-noDataError", "這種排序方式沒有可用的資料。"); // 
			TryEditLocalization("graphCombatant-toolTip", "+{0}（{1:#,0} 秒平均）"); // sec = second
			TryEditLocalization("graphEncText-noDataError", "表格目前沒有可繪製的資料..."); // 
			TryEditLocalization("graphEncText-noDataSortingError", "沒有可繪製的相容資料列...\n請改用其他欄位排序表格。"); // 
			TryEditLocalization("helpPanel-btnApplyDark", "這會套用一組適合偽深色主題的起始色彩。套用後重新啟動 ACT 效果最好。\n\n附註：WinForms 用 Microsoft 提供的功能，永遠不可能把主題做得很好看。"); // 
			TryEditLocalization("helpPanel-btnApplyDark2", "這會套用一組適合偽深色主題的起始色彩。套用後重新啟動 ACT 效果最好。\n\n附註：WinForms 用 Microsoft 提供的功能，永遠不可能把主題做得很好看。"); // 
			TryEditLocalization("helpPanel-btnExportUIBrowser", "按下這個按鈕會啟動精靈，讓你把 EQ2 的網頁瀏覽器設成 ACT 的戰鬥索引，也可以選擇解壓一個可收合、節省畫面空間的瀏覽器介面替換檔。"); // 
			TryEditLocalization("helpPanel-btnImportFile", "要從日誌檔匯入戰鬥，請用選擇器選取開始與結束日期，再選擇要解析的日誌檔。"); // 
			TryEditLocalization("helpPanel-btnOdbcDropTables", "這會對 ACT 使用的每個資料表執行 DROP 指令，刪除所有資料表資料，並從資料來源移除這些資料表。"); // 
			TryEditLocalization("helpPanel-btnOdbcTestConnection", "這會嘗試登入連線字串中指定的 ODBC 資料來源。"); // 
			TryEditLocalization("helpPanel-btnOdbcValidateTables", "這會確認 ODBC 資料來源有必要的資料表，而且資料表有必要的欄位。如果有缺少，ACT 會嘗試建立或修改資料表。必須成功才能進行 SQL 匯出。"); // 
			TryEditLocalization("helpPanel-btnResetAll", "這會重設子頁面中定義的所有色彩，需要重新啟動 ACT。"); // 
			TryEditLocalization("helpPanel-btnResetColors", "重設色彩／字型設定後需要重新啟動 ACT。"); // 
			TryEditLocalization("helpPanel-btnResetOdbcHacks", "這個按鈕會刪除所有 ODBC 修正規則，並換成一組已知適用於各種資料來源的規則，例如 MSSQL、MS Access、Postgres..."); // 
			TryEditLocalization("helpPanel-cbAutoLoadLogs", "ACT 會每隔幾秒檢查既有的日誌是否有更新，並切換到目前使用中的日誌。（不會自動檢查新檔案）"); // 
			TryEditLocalization("helpPanel-cbBlockisHit", "勾選時，回報沒有造成任何傷害的命中，仍然算作命中。不勾選時，只有造成傷害的攻擊才算成功。"); // 
			TryEditLocalization("helpPanel-cbCullAll", "建立新的區域清單時，ACT 會保留列出數量的「All」區域總計戰鬥，清理較舊的部分。"); // 
			TryEditLocalization("helpPanel-cbCullCount", "戰鬥結束時，一般戰鬥會清理到列出的數量。適用於目前或先前任何區域的戰鬥，但不影響「All」區域總計戰鬥。"); // 
			TryEditLocalization("helpPanel-cbCullCountIgnoreNoAlly", "沒有隊友、標記為「Encounter」的戰鬥，在計算要清理的舊戰鬥數量時不列入計算。"); // 
			TryEditLocalization("helpPanel-cbCullNoAlly", "戰鬥結束時，會移除所有標記為「Encounter」的戰鬥（最後一筆除外）。"); // 
			TryEditLocalization("helpPanel-cbCullOther", "建立新的區域清單時，ACT 會保留前面這麼多個區域的一般戰鬥。"); // 
			TryEditLocalization("helpPanel-cbCullTimer", "戰鬥結束時，會移除所有超過這個時間限制的戰鬥（「All」區域總計戰鬥除外）。"); // 
			TryEditLocalization("helpPanel-cbCurrentOdbc", "戰鬥中，ACT 可以每隔幾秒匯出到 ODBC 資料來源中名為 current_table 的暫存資料表。每次匯出時，資料表都會被清空並重新填入目前戰鬥的資料。只有在你和資料來源之間的連線非常快時才建議使用。"); // 
			TryEditLocalization("helpPanel-cbDisableIncrementalCaching", "這會停用戰鬥表格與迷你統計匯出的新增量快取。只有在即時計算結果和匯入的戰鬥不一致時才使用。"); // 
			TryEditLocalization("helpPanel-cbDoubleBufferLV", "勾選時，ACT 會嘗試讓主表格只做最少量的重繪。Windows XP 以前的版本通常不支援，可能造成非預期的結果。"); // 
			TryEditLocalization("helpPanel-cbEncSilenceCut", "啟用時，如果這麼多秒內都沒有記錄到任何敵對動作，就會縮短戰鬥的持續時間。這個設定應該比上方的「結束戰鬥閒置計時」短。這個設定不會讓戰鬥持續時間延長到最後一次敵對動作之後。"); // 
			TryEditLocalization("helpPanel-cbExFile", "戰鬥結束時，這個選項會匯出一個巨集檔，內容類似剪貼簿匯出。這個檔案匯出不像剪貼簿匯出有 256 字元的限制，但最多只能輸出 16 行。匯出完成後，可以用以下指令顯示結果：\n\n/do_file_commands act-export.txt\n\n你可以建立一個 EQ2 巨集來觸發這個指令。巨集檔匯出會嘗試把資料排成表格，方便閱讀。\n\n事先必須在下方選項設定要顯示到哪個頻道。如果頻道前綴留白，除非「純文字格式」選項在*每一行*前面都加上頻道，否則巨集檔將無法運作。"); // 
			TryEditLocalization("helpPanel-cbExFileColumnAlign", "啟用時，文字匯出會排成表格，每個儲存格都會補齊到該欄最長項目的長度。建議使用 {NAME10} 這類格式代替 {name}，否則該欄可能會補太多空白。"); // 
			TryEditLocalization("helpPanel-cbExGraph", "勾選時，HTML 匯出會包含主要戰鬥圖表。"); // 
			TryEditLocalization("helpPanel-cbExHTML", "EQ2 內建一個以 FireFox 為基礎的網頁瀏覽器，可以在全螢幕時檢視 ACT 匯出的資料。主要戰鬥表格會匯出成 HTML，在 EQ2 的 HTML 視窗中檢視。要開啟 HTML 視窗，請輸入：\"/browser\""); // 
			TryEditLocalization("helpPanel-cbExHTMLFTP", "勾選時，ACT 匯出 EQ2 相容的 HTML 檔後，會嘗試上傳到你指定的 FTP 伺服器。使用前請先測試設定。"); // 
			TryEditLocalization("helpPanel-cbExOdbc", "這會在戰鬥結束時自動透過 ODBC 進行 SQL 匯出。\n\n要使用這個功能，需要能連線到資料來源的 ODBC 驅動程式，並在連線字串中填入遠端主機資訊。http://connectionstrings.com/ 可以協助你建立特定 SQL 資料來源的連線字串。"); // 
			TryEditLocalization("helpPanel-cbExportBeep", "勾選時，每次匯出到剪貼簿都會發出系統預設的嗶聲。這可以提示戰鬥已經結束，有新資料可以貼到 EQ2。"); // 
			TryEditLocalization("helpPanel-cbExportDurationWallTime", "像 duration/DURATION 這類文字匯出，持續時間通常是以「結束時間－開始時間」計算。這個設定讓持續時間的文字匯出在戰鬥中時，以日誌檔的「最後估計時間」作為戰鬥的結束時間。不在戰鬥中時，一律使用戰鬥的結束時間。"); // 
			TryEditLocalization("helpPanel-cbExportFilterSpace", "勾選時，迷你統計視窗和剪貼簿匯出會排除名字中有空格的戰鬥單位。這會排除大部分怪物，例如「a giant bat」或「King Drayek」，但不會排除「Anguis」或「Frostbite」。"); // 
			TryEditLocalization("helpPanel-cbExText", "戰鬥結束後，會把這場戰鬥的戰鬥單位摘要匯出到剪貼簿。這些摘要可以按 Ctrl-V 貼到 EQ2，並可在「一般選項」→「純文字格式」→「剪貼簿匯出格式」中自訂。"); // 
			TryEditLocalization("helpPanel-cbFrameBorders", "這個設定會在 ACT 視窗邊緣加上彩色面板，蓋住分頁控制項固定的灰色邊框。"); // 
			TryEditLocalization("helpPanel-cbGCollectOnClear", "啟用後，ACT 在清除戰鬥紀錄時會呼叫 GCCollect。這會讓「清除戰鬥紀錄」按鈕花更多時間，也曾發生讓 ACT 完全卡住直到重新啟動的情況。只有在 ACT 長時間使用都不釋放記憶體時才使用。"); // 
			TryEditLocalization("helpPanel-cbGermanMergeNames", "啟用時，有文法變化的戰鬥單位名稱，例如：ruhiger Wachposten、ruhigen Wachpostens s、ruhigen Wachposten、ruhige Wachposten、ruhigen Wachposten en，都會顯示為同一個戰鬥單位。（以戰鬥中最先出現的名稱為準）"); // 
			TryEditLocalization("helpPanel-cbGExpEnd", "看到「You gain bonus experience for defeating the encounter!」時，視為戰鬥結束。\n（一秒內出現兩次「You convert experience into achievement experience!」也會觸發。）"); // 
			TryEditLocalization("helpPanel-cbGraphSoloInc", "不勾選時，單一戰鬥單位的圖表只會顯示輸出傷害的 DPS 線。勾選時，也會產生承受傷害與承受治療的 DPS 線。（產生時會稍微多用一點 CPU 時間）"); // 
			TryEditLocalization("helpPanel-cbHtmlTimers", "勾選時，ACT 會匯出一個 HTML 頁面，顯示計時器視窗目前的畫面。計時器畫面的尺寸和原本視窗相同，請依需要調整大小。"); // 
			TryEditLocalization("helpPanel-cbIdleEnd", "如果 N 秒內都沒有觀察到攻擊等戰鬥動作，就視為戰鬥結束。"); // 
			TryEditLocalization("helpPanel-cbIdleTimerEnd", "這原本是固定的預設行為，現在變成選項：ACT 可以在內部計算閒置秒數，而不必等到日誌出現比最後一次戰鬥動作晚夠久的時間戳記。停用時，ACT 只依時間戳記結束戰鬥；如果沒有解析到新的日誌行，在 EQ2 出現新的日誌時間戳記*之前*，戰鬥可能永遠不會結束。啟用時，計時器也不會嚴格依計時結束戰鬥，而是在（沒有日誌時間戳記的情況下）多等兩秒後才結束。"); // 
			TryEditLocalization("helpPanel-cbKillEnd", "隊友擊倒其他戰鬥單位時，視為戰鬥結束。"); // 
			TryEditLocalization("helpPanel-cbLcdRoute", "連線到 ACT Clipboard Sharer 時，使用這個選項會把所有 LCD 資料轉送到已連線電腦鍵盤上的 G15 LCD。這樣即使 ACT 和 EQ2 在不同電腦上執行，仍保有所有 LCD 功能。"); // 
			TryEditLocalization("helpPanel-cbLongEncDuration", "以前只用計時結束戰鬥時，倒數期間施放的治療會影響戰鬥的總持續時間，進而影響 ExtDPS。不勾選時，最後一次戰鬥動作之後的治療仍會記錄到戰鬥結束為止，但不會影響戰鬥的持續時間。"); // 
			TryEditLocalization("helpPanel-cbMiniClickThrough", "啟用時，滑鼠操作不會影響迷你視窗。搭配透明度設定，就能同時看穿視窗並點擊後方的東西。當然，在停用滑鼠穿透之前，就無法用一般方式移動或關閉這個視窗。注意：在主視窗的「顯示迷你視窗」按鈕上按右鍵，可以切換這個選項。"); // 
			TryEditLocalization("helpPanel-cbMiniColumnAlign", "啟用時，文字匯出會排成表格，每個儲存格都會補齊到該欄最長項目的長度。對齊效果取決於選擇的字型。建議使用 {NAME10} 這類格式代替 {name}，否則該欄可能會補太多空白。"); // 
			TryEditLocalization("helpPanel-cbMultiDamageIsOne", "啟用時，一次帶有多種傷害類型的攻擊，例如「300 crushing, 5 poison and 5 disease damage」，會顯示為一次總攻擊：300/5/5 crushing/poison/disease，內部視為 310。停用時，每種傷害類型都會顯示為獨立的一次攻擊，也就是三次攻擊：300 crushing；5 poison；5 disease。把一次攻擊拆成多次，會影響命中率的計算。"); // 
			TryEditLocalization("helpPanel-cbOnlyGraphAllies", "勾選時，簡易戰鬥長條圖只會顯示你的隊友。"); // 
			TryEditLocalization("helpPanel-cbOriginalLoglineCustomTriggers", "啟用時，傳給自訂觸發器的是原始日誌行，而不是經插件修改或去掉時間戳記的版本。"); // 
			TryEditLocalization("helpPanel-cbOriginalLoglineViewLogs", "啟用時，「檢視日誌」中顯示的是原始日誌行，而不是經插件修改的版本。"); // 
			TryEditLocalization("helpPanel-cbPetIsMaster", "勾選時，召喚物不會顯示為獨立項目，而是當作主人底下的一個技能。不勾選時，召喚物會被視為獨立的戰鬥單位，有自己的統計，和主人無關。\n這個設定不會追溯：已經發生的戰鬥不會因此合併或拆開召喚物與主人，只影響之後的戰鬥。\n\n\n自從 LU19 之後，<Purpose 標籤> 只顯示在召喚物名字下方、不會出現在日誌檔中，解析器無法自動判斷召喚物屬於誰。"); // 
			TryEditLocalization("helpPanel-cbRecalcWardedHits", "啟用時，緊接在護盾吸收之後的無傷害命中或減傷命中，會加上吸收量。Stoneskin 造成的無傷害命中無法重新計算。"); // 
			TryEditLocalization("helpPanel-cbRecordLogs", "勾選時，ACT 會記錄戰鬥期間出現的所有日誌行。之後可以在戰鬥上按右鍵，選擇「檢視日誌」來瀏覽或搜尋。與預設設定相比，停用這個選項可減少略少於 45% 的記憶體使用量。匯出的 ACT 檔案會保留這些已記錄的日誌。"); // 
			TryEditLocalization("helpPanel-cbRestrictToAll", "勾選時，每個戰鬥單位底下只有標示 (Ref)（參考）的傷害類型項目會完整建立。例如「Melee (Out)」不會再分別顯示 All、crush、slash，只會顯示合併 crush/slash 的 All。因為有 (Ref) 標記，crush 和 slash 仍可在「All Outgoing (Ref)」底下找到，只是清單會比較擁擠。\n與預設設定相比，啟用這個選項可減少略少於 10% 的 CPU 使用量，以及略多於 10% 的記憶體使用量。不勾選時，所有項目都會依邏輯分類完整建立。"); // 
			TryEditLocalization("helpPanel-cbSExpEnd", "看到「You gain experience!」時，視為戰鬥結束。\n（出現「You convert experience into achievement experience!」也會觸發。）"); // 
			TryEditLocalization("helpPanel-cbSqlSafeMode", "安全模式下，SQL 指令會一次送出一筆並檢查伺服器回應。否則指令會以每批 100 列送出，雖然比較快，但除錯比較困難。"); // 
			TryEditLocalization("helpPanel-cbSwarmIsMaster", "啟用時，「Дух огня (персонажа)」、「Wässrige Horde des Character」等類似命名的召喚物，攻擊傷害會加到主人身上，而不是另外列為獨立項目。承受的攻擊*不會*轉到主人的資料。"); // 
			TryEditLocalization("helpPanel-cbUnblockFiles", "從瀏覽器下載的檔案會帶有一個檔案屬性，讓 Windows 封鎖直接執行。這個設定會掃描 ACT 要使用的檔案與資料夾是否有這個檔案系統標記，並提供解除標記的選項。這對插件非常重要。"); // 
			TryEditLocalization("helpPanel-cbWebServerEnabled", "ACT 網頁介面的外觀有點類似 EQ2 的 HTML 匯出。不同的是，網頁介面不是由中繼 HTML 檔構成，而是在收到請求時才產生 HTML。預設可以看到自動更新的目前戰鬥表格、迷你視窗文字（支援多組預設格式）、技能計時器，以及一個可瀏覽 ACT 記憶體中所有戰鬥資料的頁面。目前還沒有提供以這些資料為基礎的右鍵選單報表，但可以用插件擴充網頁介面。"); // 
			TryEditLocalization("helpPanel-cbWebServerShowReq", "啟用時會顯示所有 HTTP 請求。否則像頁面中自動更新的部分或 .css/.js 檔這類請求會被隱藏（除非非常大）。一次對「/timers」的請求（一律顯示）也可能引發對「/ACT.js」、「/ACT.css」和「/timers.body」（選擇性顯示）的請求。"); // 
			TryEditLocalization("helpPanel-cbWmpRequireInvoke", "要求音效在 UI 執行緒上播放。如果 ACT 在應該播放音效時似乎會卡住，就不要使用。"); // 
			TryEditLocalization("helpPanel-cbZoneAllListing", "每個區域分支的第一筆戰鬥，可以是一個「All」項目，它會合併該區域其他戰鬥的所有資料。在該區域持續戰鬥時，All 項目會即時更新。All 戰鬥項目的內容，等同於把該區域所有戰鬥合併後的結果。\n\n與預設選項相比，停用這個選項可減少略多於 10% 的記憶體與 CPU 使用量。"); // 
			TryEditLocalization("helpPanel-ccDGAllyText", "被標記為隊友的戰鬥單位名稱的文字色。"); // 
			TryEditLocalization("helpPanel-ccDGPersonalBackcolor", "主表格中你自己那一列的背景色。"); // 
			TryEditLocalization("helpPanel-ccEncLabel1", "所有敵人都被擊敗的戰鬥所使用的色彩。"); // 
			TryEditLocalization("helpPanel-ccEncLabel2", "結果不明的戰鬥所使用的色彩。"); // 
			TryEditLocalization("helpPanel-ccEncLabel3", "所有隊友都被擊敗的戰鬥所使用的色彩。"); // 
			TryEditLocalization("helpPanel-ColorRestart", "變更這些色彩需要重新啟動 ACT。"); // 
			TryEditLocalization("helpPanel-CurrentExports", "勾選後會建立一個自訂 HTML 頁面，內含自動更新的圖表或表格。頁面會依使用者指定的間隔自動重新整理，大致即時地呈現戰鬥狀況。"); // 
			TryEditLocalization("helpPanel-ddlGraphPriority", "這個設定會變更產生圖表的優先權。每個程式都有優先權，預設通常是「一般」，優先權決定目前工作能分到多少 CPU 時間。設為「最低（閒置）」時，產生圖表只會使用其他程式沒用到的 CPU 時間；如果 EQ2 正在執行，幾乎分不到時間。「一般」優先權會讓 ACT 和其他工作（例如 EQ2）分到相同的 CPU 時間。「高於一般」（不建議）會讓產生圖表的優先權高於大部分程式，可能讓 EQ2 明顯卡頓或短暫停頓。產生圖表時，ACT 的介面也可能沒有回應。"); // 
			TryEditLocalization("helpPanel-ddlLanguage", "這會把解析引擎切換到另一種語言，或切換成只用技能計時器的模式。"); // 
			TryEditLocalization("helpPanel-defaultText", "將滑鼠移到項目上，可以檢視更詳細的說明。"); // 
			TryEditLocalization("helpPanel-ExFTPPASV", "如果你在路由器後面或有多張網路卡，可能需要使用被動模式傳輸。如果目標 FTP 伺服器也處在相同狀況（只能用 PASV），你就必須使用主動模式。兩台都需要 PASV 模式的電腦之間無法建立 FTP 傳輸。"); // 
			TryEditLocalization("helpPanel-gbOdbcHacks", "這個區段包含一些規則：當連線字串符合規則時，會修改所有送往資料來源的指令。可以按「重設」按鈕預先填入已知的規則作為參考。"); // 
			TryEditLocalization("helpPanel-GraphSize", "這會設定 HTML 匯出與 EQ2 檢視時的圖表圖片尺寸。"); // 
			TryEditLocalization("helpPanel-GraphType", "選擇主要戰鬥畫面的圖表繪製方式。"); // 
			TryEditLocalization("helpPanel-invertLuminosity", "這些設定會反轉插件可能定義的色彩（例如主表格儲存格色彩）的亮度值。純灰色反轉後不變，但你可以對反轉後的值套用偏移來調亮／調暗色彩，並整體增加／減少色彩飽和度。這些設定不會變更上方明確定義的色彩。"); // 
			TryEditLocalization("helpPanel-IO_ExportAct", "這個功能會匯出一個壓縮的二進位檔，之後可以由 ACT 匯入來重建戰鬥。如果想把多場戰鬥匯出成一個檔案，請使用主畫面分頁的「顯示核取方塊」功能。"); // 
			TryEditLocalization("helpPanel-IO_ExportHtml", "這個功能會把所選的戰鬥匯出成單一個靜態 HTML 檔，由 JavaScript 和 CSS 控制。"); // 
			TryEditLocalization("helpPanel-IO_ImportAct", "這個功能專門用來匯入由 ACT 匯出的 *.act 檔案。"); // 
			TryEditLocalization("helpPanel-IO_ImportClip", "按「從剪貼簿匯入」按鈕，就會像匯入日誌檔一樣匯入剪貼簿內容。"); // 
			TryEditLocalization("helpPanel-IO_ImportLog", "選擇要解析的檔案前，請先選擇開始與結束點。"); // 
			TryEditLocalization("helpPanel-IO_XmlFile", "這個功能是應使用者要求加入的。我不知道它有什麼實際用途。"); // 
			TryEditLocalization("helpPanel-lblExFileLines", "ACT 建立的巨集檔最多只會包含這麼多個指令。注意：EQ2 在伺服器端有過濾機制，防止在公開頻道洗頻。無論如何，短時間內在公開頻道都無法超過 16 個聊天指令。"); // 
			TryEditLocalization("helpPanel-lblExportSound", "ACT 建立剪貼簿匯出、巨集匯出等內容時（不論是手動或戰鬥後立即建立）播放的音效。"); // 
			TryEditLocalization("helpPanel-lblSplitFile", "只要檔案沒有被其他程式鎖住，ACT 在開啟或關閉檔案時（超過這個大小）會嘗試把檔案改名為加上日期的名稱。"); // 
			TryEditLocalization("helpPanel-lblWebServerPort", "接受 HTTP 請求的監聽連接埠。如果使用非標準連接埠（80 以外），用戶端必須在網址中加上連接埠，例如：http://127.0.0.1:80/"); // 
			TryEditLocalization("helpPanel-LogPriority", "這個設定會變更一般日誌解析的優先權。每個程式都有優先權，預設通常是「一般」，優先權決定目前工作能分到多少 CPU 時間。設為「最低（閒置）」時，日誌解析只會使用其他程式沒用到的 CPU 時間；如果 EQ2 正在執行，幾乎分不到時間。「一般」優先權會讓 ACT 和其他工作（例如 EQ2）分到相同的 CPU 時間。\n\n如果 EQ2 執行時 ACT 似乎跟不上日誌解析，可以考慮設為「高於一般」。\n\n要讓這個設定生效，必須重新啟動 ACT，或關閉後重新開啟目前的日誌。"); // 
			TryEditLocalization("helpPanel-Options_MiniParse", "迷你統計視窗是一個小型的純文字畫面，顯示目前的戰鬥。按角落的紅色按鈕也可以顯示圖表。要變更顯示的資訊，請為新的匯出格式建立一組預設格式。"); // 
			TryEditLocalization("helpPanel-Options_Odbc", "這個區段用來把 ACT 資料匯出到 SQL 資料來源。ACT 使用 ODBC 連線到這些資料來源，本機必須安裝對應資料來源類型的 ODBC 驅動程式。"); // 
			TryEditLocalization("helpPanel-Options_SelectiveParsing", "選擇性解析的用途是限制顯示的資料。左側的清單決定哪些戰鬥單位會用於資料／匯出。"); // 
			TryEditLocalization("helpPanel-Options_Sound", "這個面板用來設定 ACT 在不同事件時發出的各種音效。指令音效是指你在遊戲中輸入文字與 ACT 互動時，例如「/act end」或「/e end」。其他音效則是 ACT 為了其他目的想引起你注意時，例如有更新，甚至是播放不存在的音效時發生錯誤。\n\n下方的選項按鈕用來切換 ACT 透過哪一種 API 發出音效。Windows API 非常基本，是為了相容性而保留；大部分情況下 WMP 就足夠了。"); // 
			TryEditLocalization("helpPanel-Options_TableAttackType", "這些是在樹狀檢視中點選「crush」或「Smite」這類節點時，主畫面表格會顯示的欄位。這個表格會列出所選技能名稱的每一次戰鬥動作。"); // 
			TryEditLocalization("helpPanel-Options_TableCombatant", "這些是在樹狀檢視中點選「PlayerName」或「MobName」這類節點時，主畫面表格會顯示的欄位。這個表格會列出該戰鬥單位的所有傷害類型分類。"); // 
			TryEditLocalization("helpPanel-Options_TableDamageType", "這些是在樹狀檢視中點選「Outgoing Damage」或「Healed」這類節點時，主畫面表格會顯示的欄位。這個表格會列出所選傷害類型分類底下的所有技能名稱。"); // 
			TryEditLocalization("helpPanel-Options_TableEnc", "這些是在樹狀檢視中點選「Mobname - [1:23] 12:01:02 PM」這類節點時，主畫面表格會顯示的欄位。這個表格會列出所選戰鬥的所有戰鬥單位。"); // 
			TryEditLocalization("helpPanel-Options_TableZone", "這些是在樹狀檢視中點選「Import/Merge [1]」或「ZoneName [3] 12:00:00 PM」這類節點時，主畫面表格會顯示的欄位。這個表格會列出該節點（區域）的所有戰鬥。"); // 
			TryEditLocalization("helpPanel-rbSParseFull", "完整選擇性解析只應在附近有其他隊伍的小隊中使用。戰鬥開始時，設定就會鎖定在該場戰鬥。使用這個功能可能讓 ExtDPS 的計算結果和其他 ACT 或其他解析器不同，取決於它們使用的限制選項。戰鬥發生後，除非重新解析那場戰鬥，否則無法再新增或移除戰鬥單位。完整選擇性解析會造成資料缺口，在用 ACT 分析戰鬥或統計時不應使用，因為它無法呈現戰鬥的完整「全貌」。"); // 
			TryEditLocalization("helpPanel-SampleType", "這些設定決定 X 軸上有多少個 DPS 取樣點。如果戰鬥長一分鐘，選擇「固定 DPS 取樣數（6）」時，X 軸上會有六個點，每 10 秒一個。選擇「每 15 秒取樣一次 DPS」時，會有四個 DPS 點，每 15 秒一個。固定取樣數適合讓圖表無論戰鬥多長都容易閱讀；固定取樣間隔則適合和其他時間軸比較。"); // 
			TryEditLocalization("helpPanel-soundTts-correction", "使用正規表示式找出 TTS 字串中的部分內容，並替換成指定的修正文字。主要用來修正發音。"); // 
			TryEditLocalization("helpPanel-soundTts-lblTtsMethod", "目前使用的 TTS 引擎方式"); // 
			TryEditLocalization("helpPanel-soundTts-linkTtsCpl", "開啟傳統的「文字轉換語音」控制台。Windows 10/11 的「設定」App 只影響 UWP 應用程式，不影響 ACT。"); // 
			TryEditLocalization("helpPanel-soundTts-rbTtsSapiDirect", "直接使用 Windows SAPI。和另一個設定及其他 WAV 音效檔相比，音量曲線會不同。"); // 
			TryEditLocalization("helpPanel-soundTts-rbTtsSapiWav", "使用 Windows SAPI 產生的暫存 WAV 檔。這個方式原本是為了在執行吃重 CPU 的遊戲時，無法穩定播放 TTS 的低效能電腦而設計。"); // 
			TryEditLocalization("helpPanel-soundTts-TestTts", "輸入一段文字，用目前的規則與引擎朗讀"); // 
			TryEditLocalization("helpPanel-tbActTitle", "這會變更 ACT 主視窗的標題文字。{0} 會換成匯入／匯出指示，{1} 換成戰鬥指示，{2} 換成日誌活動指示，{3} 換成目前區域名稱，{4} 換成目前的日誌時間，{5} 換成目前的估計時間。\n\n預設：{0}{1}Advanced Combat Tracker{2} - {3} - Log Time: {4} (Est. {5})"); // 
			TryEditLocalization("helpPanel-tbCharName", "開啟日誌檔時會忽略這個設定；但如果 ACT 只當作離線解析器使用，就會用這個設定填入你的名字，而不是使用「YOU」。"); // 
			TryEditLocalization("helpPanel-tbConvertXml", "你可以把 ACT 設定檔的一部分貼到這個文字方塊，轉換成分享片段。其他人複製這個片段並按角落的 [匯入 XML] 按鈕，就能匯入其中的設定。"); // 
			TryEditLocalization("helpPanel-tbExFileName", "這個匯出檔名是相對於遊戲資料夾的路徑，也可以是絕對路徑。"); // 
			TryEditLocalization("helpPanel-TextFormatAddPreset", "把這些格式選項儲存到下拉清單。"); // 
			TryEditLocalization("helpPanel-TextFormatAllies", "隊友格式字串。（第一行格式）"); // 
			TryEditLocalization("helpPanel-TextFormatAlliesOnly", "勾選時，只有在戰鬥中被證實是隊友的戰鬥單位才會包含在匯出中，包括治療你或其他已證實的隊友，或攻擊你的敵人。如果整場戰鬥都沒有任何隊友，則會匯出所有戰鬥單位。"); // 
			TryEditLocalization("helpPanel-TextFormatAlliesStats", "勾選時，隊友的總計會加在一般匯出內容的前面。"); // 
			TryEditLocalization("helpPanel-TextFormatPlayers", "每位玩家的格式字串。（重複格式）"); // 
			TryEditLocalization("helpPanel-TextFormatPreset", "用已儲存的預設格式取代目前的格式。"); // 
			TryEditLocalization("helpPanel-TextFormatRemovePreset", "從下拉清單移除目前選擇的格式。"); // 
			TryEditLocalization("helpPanel-TextFormatSort", "這個格式選項使用的排序方式。"); // 
			TryEditLocalization("helpPanel-xmlShare", "這個區段用來匯入自訂觸發器或技能計時器等小型設定片段。這些片段通常是從遊戲聊天中解析出來，但也可以從其他地方複製後貼上。\n\n在聊天中偵測到 XML 片段時，預設會在第三個（黃色）清單方塊中顯示角色名稱與資料類型。你可以點選該資料，在右側文字方塊中檢視內容，然後選擇匯入或刪除。\n\n如果想一律匯入某個角色的資料，可以在黃色清單方塊上方的文字方塊輸入角色名稱，再按上方的「新增」按鈕。同樣地，也有一份一律忽略其資料的角色清單。你可以取消勾選暫時停用某個接受／拒絕項目，或直接在任一清單使用「移除」按鈕。\n\n你也可能從其他來源拿到為這個功能製作的 XML 片段。不必請別人用密語傳給你，可以直接貼到「匯入／刪除」按鈕上方較大的文字方塊，它就會以自訂項目出現，讓你匯入或刪除。\n\n要用自己的資料建立片段，請到「技能計時器」選項頁面或「自訂觸發器」分頁，在清單項目上按右鍵，選擇「複製為可分享的 XML」。如果要在 EQ2 聊天中傳送，XML 片段必須單獨傳送，不能包含其他聊天內容或空格。"); // 
			TryEditLocalization("helpPanel-xmlSubscription", "這個區段用來與外部的 ACT 設定保持同步。XML 設定檔可以放在網路上，ACT 可以在啟動時或依需求檢查這些檔案是否有更新（依時間戳記判斷），並可設定為自動匯入，或在有更新時通知使用者。\n\n上方的清單方塊會列出已在監看的外部檔案網址。要新增項目，請在標示的文字方塊中輸入網址，選擇更新選項後按「新增／編輯」。更新選項可以讓 ACT 檢查但忽略已更新的檔案、用訊息方塊通知你，或在偵測到更新時自動匯入外部 XML 檔案。「查詢網址」按鈕會在網址有效時列出其大致內容，以及被標記為變更的時間。「在瀏覽器中檢視」連結會用預設瀏覽器開啟網址。\n\n「立即檢查」按鈕會依需求檢查所有網址是否有變更，並勾選已更新的檔案。如果網址已更新但設為忽略，會以灰色勾號標示。你可以點選項目手動勾選或取消勾選。\n\n「更新勾選項目」按鈕會匯入所有以一般勾號標示的項目，無論是否偵測到變更。"); // 
			TryEditLocalization("htmlText-currentEncounter", "目前戰鬥"); // 
			TryEditLocalization("htmlText-lastEnc", "上一場戰鬥"); // 
			TryEditLocalization("htmlText-lastUpdated", "最後更新： "); // 
			TryEditLocalization("htmlText-return", "回到索引"); // 
			TryEditLocalization("htmlText-timers", "計時器視窗"); // 
			TryEditLocalization("ioExport", "匯出戰鬥"); // 
			TryEditLocalization("ioExportAct", "匯出為 *.act 檔"); // 
			TryEditLocalization("ioExportHtml", "匯出為 HTML 頁面"); // 
			TryEditLocalization("ioImport", "匯入戰鬥"); // Import/Export tab treeview
			TryEditLocalization("ioImportAct", "匯入 *.act 檔"); // 
			TryEditLocalization("ioImportClip", "匯入剪貼簿"); // 
			TryEditLocalization("ioImportLog", "匯入日誌檔"); // 
			TryEditLocalization("ioOdbc", "匯出到 SQL/ODBC"); // 
			TryEditLocalization("ioXmlFile", "匯出為 XML 檔"); // 
			TryEditLocalization("messageBox-avoidanceCopyDetail", "\n\n要把這些內容複製到 Windows 剪貼簿嗎？"); // 
			TryEditLocalization("messageBox-clipboardNoText", "剪貼簿內容無法轉換成純文字資料。"); // 
			TryEditLocalization("messageBox-clipConnectError", "\n\n指定的電腦是否正在執行 ACT Clipboard Sharer 程式？\n\n如果遊戲和 ACT 在同一台電腦上執行，請不要使用這個功能"); // 
			TryEditLocalization("messageBox-cullHistory", "已刪除 {0} 筆紀錄（共 {1} 筆）。"); // 
			TryEditLocalization("messageBox-duplicatePlugin", "插件 {0} 似乎被重複載入了。"); // 
			TryEditLocalization("messageBox-eq2FolderWizard", "偵測到的 EQ2 路徑：\n{0}\n\n這樣正確嗎？"); // 
			TryEditLocalization("messageBox-eq2NotFound", "在這個資料夾中找不到 EverQuest2.exe。如果你使用的是國際版，可能需要選擇「LP_REGION_??_??」資料夾。"); // 
			TryEditLocalization("messageBox-exportNoEncounters", "請在樹狀檢視中選擇一場戰鬥。"); // 
			TryEditLocalization("messageBox-exportNoOptions", "請選擇要在匯出中顯示的內容。"); // 
			TryEditLocalization("messageBox-feedbackNoComments", "你沒有輸入任何意見。"); // 
			TryEditLocalization("messageBox-feedbackNoEmail", "你沒有輸入電子郵件地址。如果你需要技術支援或協助，將無法聯絡你。\n如果你回報的是罕見的錯誤，沒有你提供更多資訊，可能無法修正。\n\n確定要讓電子郵件留白嗎？"); // 
			TryEditLocalization("messageBox-feedbackShort", "你的意見似乎很短。如果你是在回報問題，描述得越詳細越好。如果問題描述不夠，我只能用猜的……可能完全無法回覆。\n\n要繼續送出意見嗎？"); // 
			TryEditLocalization("messageBox-feedbackSuccess", "意見已送出。"); // 
			TryEditLocalization("messageBox-ftpConnectionTest", "測試期間 ACT 可能會沒有回應。請在測試進行時至少等待 30 秒；如果出現防火牆通知，請允許存取。"); // 
			TryEditLocalization("messageBox-ftpTestSuccess", "\n\n=============================\n測試成功完成。\n\n"); // 
			TryEditLocalization("messageBox-htmlNoFileAccess", "無法寫入必要的檔案。\n\n{0}"); // 
			TryEditLocalization("messageBox-importDateTimeFail", "在檔案中找不到指定的日期範圍。"); // 
			TryEditLocalization("messageBox-importHistoryNoLogMatch", "找不到可能包含此日期範圍的角色日誌檔，請自行找出這個檔案。"); // 
			TryEditLocalization("messageBox-importParseError", "解析時發生無法復原的錯誤：\n{0}\n解析位置：{1}\n\n{2}\n\n要忽略這個錯誤並繼續嗎？"); // 
			TryEditLocalization("messageBox-invalidRegex", "正規表示式的語法有問題：\n{0}\n\n請按「正規表示式」連結，或到論壇取得建立 Regex 比對的更多協助。"); // 
			TryEditLocalization("messageBox-localSecurityPolicy", "因為本機的安全性設定，程式不允許執行這個操作。\n如果你是從網路上的電腦執行這個程式，請複製到本機後再執行。\n\n"); // 
			TryEditLocalization("messageBox-noFileFound", "指定的路徑不存在。"); // 
			TryEditLocalization("messageBox-odbcDropTables", "這個程序會刪除所有 ACT 相關的資料表資料，並從資料庫移除這些資料表。\n完成後無法復原，必須重新建立資料表，ACT 才能再次儲存資料。\n\n確定要繼續嗎？"); // 
			TryEditLocalization("messageBox-openLogWizard", "\n顯示的日誌檔是你想用 ACT 開啟的那一個嗎？"); // 
			TryEditLocalization("messageBox-openLogWizardNoFolder", "這個資料夾裡沒有 logs 資料夾。必須在 EQ2 中啟用日誌記錄才能使用 ACT。在 EQ2 中輸入「/log」可以查看日誌記錄狀態。"); // 
			TryEditLocalization("messageBox-openLogWizardNoLogs", "這個資料夾或子資料夾中似乎沒有任何日誌。必須在 EQ2 中啟用日誌記錄才能使用 ACT。在 EQ2 中輸入「/log」可以查看日誌記錄狀態。"); // 
			TryEditLocalization("messageBox-playerRemoveError", "請在清單中選擇要移除的名稱。"); // 
			TryEditLocalization("messageBox-pluginCompileError", "編譯插件原始碼檔時發生錯誤。\n\n詳細資訊請參考「插件資訊」面板。"); // 
			TryEditLocalization("messageBox-pluginImageError", "所選檔案不是有效的 ACT 插件，或已經損壞。"); // 
			TryEditLocalization("messageBox-pluginInvalid", "這個組件沒有實作 ACT 插件介面的類別，或是掃描組件時發生錯誤。"); // 
			TryEditLocalization("messageBox-removePlugin", "確定要移除插件 {0} 嗎？"); // 
			TryEditLocalization("messageBox-searchResults", "搜尋到 {0} 筆結果。"); // 
			TryEditLocalization("messageBox-sortingColumnError", "請選擇一個要排序的欄位。"); // 
			TryEditLocalization("messageBoxText-abilityRedirectError", "請填寫「技能」與「轉給」兩個欄位，並選擇技能類型。"); // 
			TryEditLocalization("messageBoxText-addCalcTimer", "最短的計算冷卻時間已傳送到技能計時器選項。要現在新增／取代這個計時器嗎？"); // 
			TryEditLocalization("messageBoxText-AlreadyLoadedAssembly", "這個檔案已經載入記憶體。請先重新啟動 ACT 再繼續。"); // 
			TryEditLocalization("messageBoxText-colorRestart", "請重新啟動 ACT 以完成這些色彩變更。"); // 
			TryEditLocalization("messageBoxText-combatantRenameError", "請填寫「之前」與「之後」兩個欄位。"); // 
			TryEditLocalization("messageBoxText-ctBenchComplete1", "基準效能測試花費的時間太短，沒有參考價值。請選擇另一場日誌行數更多的戰鬥。"); // 
			TryEditLocalization("messageBoxText-ctBenchComplete2", "效能測試完成。\n\n找出比基準耗費多很多倍的自訂觸發器加以最佳化；或者，如果還沒限定區域，可以把它們限定在特定區域。"); // 
			TryEditLocalization("messageBoxText-ctBenchNoSelection", "請在左側的樹狀檢視中選擇一場戰鬥。"); // 
			TryEditLocalization("messageBoxText-ctBenchSmallSelection", "請選擇日誌行數超過 1000 行的戰鬥。"); // 
			TryEditLocalization("messageBoxText-customTriggerDeleteMultiple", "確定要刪除「{1}」底下的 {0} 個自訂觸發器嗎？"); // 
			TryEditLocalization("messageBoxText-exFilePrefixBlank", "讓這個欄位留白很危險：除非使用的剪貼簿格式在每一行前面都正確加上頻道指令，否則產生的巨集檔將無法運作。"); // 
			TryEditLocalization("messageBoxText-fatalUnhandledException", "發生未處理的例外狀況，ACT 可能會關閉。\n按 Ctrl-C 可以複製這個訊息方塊。\n\n{0}"); // 
			TryEditLocalization("messageBoxText-getPlugins409", "遠端伺服器回傳 409 狀態錯誤。\n\n這可能是防機器人機制。如果你正在使用 VPN，請試著關掉 VPN 再下載。"); // 
			TryEditLocalization("messageBoxText-getPlugins429", "遠端伺服器回傳 429 狀態錯誤。\n\n這可能表示你最近太多次存取這個資源，請稍後再試。"); // 
			TryEditLocalization("messageBoxText-getPluginsApplied", "插件已新增並啟動。"); // 
			TryEditLocalization("messageBoxText-getPluginsAppliedZip", "已從 ZIP 新增並啟動 {0} 個插件。"); // 
			TryEditLocalization("messageBoxText-getPluginsApplyFail", "下載的檔案中沒有可以載入的插件。"); // 
			TryEditLocalization("messageBoxText-getPluginsUnknownFile", "下載的檔案不是預期的插件類型。"); // 
			TryEditLocalization("messageBoxText-importAbort", "要中止匯入程序嗎？"); // 
			TryEditLocalization("messageBoxText-noPluginPath", "找不到插件檔案「{0}」。你是要使用「取得插件」對話方塊嗎？"); // 
			TryEditLocalization("messageBoxText-pluginInternetBlocked", "{0}\n\n---\n\n建議：插件（{1}）可能因為被標記為來自網際網路而無法載入。請在檔案上按右鍵，選擇「內容」，然後解除封鎖。\n\n如果這個插件還附帶其他檔案，也請一併解除封鎖。"); // 
			TryEditLocalization("messageBoxText-pluginWizParserAdded", "解析插件已新增並啟動。"); // 
			TryEditLocalization("messageBoxText-restartAct", "必須重新啟動 ACT 才能套用變更。"); // 
			TryEditLocalization("messageBoxText-spellTimerDeleteMultiple", "確定要刪除「{1}」底下的 {0} 個技能計時器嗎？"); // 
			TryEditLocalization("messageBoxText-startupWizEQ2", "ACT 會用於 EverQuest II 嗎？"); // 
			TryEditLocalization("messageBoxText-startupWizFF14", "ACT 會用於 Final Fantasy XIV 嗎？"); // 
			TryEditLocalization("messageBoxText-startupWizManualSelect", "請手動選擇你的遊戲日誌檔。"); // 
			TryEditLocalization("messageBoxText-startupWizParserWarn", "簡易偵測顯示你可能已經啟用了一個解析插件。新增其他插件前，請先檢查「插件」分頁。"); // 
			TryEditLocalization("messageBoxText-unblock1a", "下列 {0} 個檔案是從網際網路下載的，目前仍被封鎖：\n\n{1}\n\n要解除封鎖嗎？按 [取消] 以後就不再詢問。"); // 
			TryEditLocalization("messageBoxText-unblock1b", "還有 {0} 個檔案..."); // A count of additional blocked files not listed.
			TryEditLocalization("messageBoxText-unblockFail", "並非所有檔案都能解除封鎖。請試著以系統管理員身分執行 ACT。\n\n{0}"); // 
			TryEditLocalization("messageBoxText-viewLogsDisabled", "ACT 目前不允許將日誌行和戰鬥物件一起儲存。\n\n請在「其他」選項頁面找到「解析時記錄所有日誌行。」這個選項。"); // 
			TryEditLocalization("messageBoxText-xmlShareInvalid", "這個功能只用於匯入 XML 分享片段。如果要匯入 XML 設定檔，請使用「選項」→「設定匯入／匯出」中的「匯入」按鈕。"); // 
			TryEditLocalization("messageboxText-xmlShareUnknown", "{0}：沒有任何 XML 片段處理程式將這個片段標記為已處理。這種分享類型是否需要插件？"); // 
			TryEditLocalization("messageBoxText-xmlSnippetNotUsed", "{0}：沒有任何 XML 片段處理程式將這個片段標記為已使用。這種分享類型可能需要插件。"); // 
			TryEditLocalization("messageBoxText-xmlSubsImportNoUpdates", "沒有需要更新的外部 XML 檔案。"); // 
			TryEditLocalization("messageBoxText-xmlSubsImportQuestion1", "{0} -- 已過時。\n\n"); // {0} is a URL
			TryEditLocalization("messageBoxText-xmlSubsImportQuestion2", "警告：{0} -- 已過時但被設為忽略。\n\n"); // {0} is a URL
			TryEditLocalization("messageBoxText-xmlSubsImportQuestion3", "要現在匯入嗎？"); // 
			TryEditLocalization("messageBoxText-xmlSubsUpdatesComplete", "已匯入 {0} 個外部 XML 檔案。"); // 
			TryEditLocalization("messageBoxTitle-abilityRedirectError", "輸入無效"); // 
			TryEditLocalization("messageBoxTitle-addCalcTimer", "現在新增計時器？"); // 
			TryEditLocalization("messageBoxTitle-avoidanceCopyDetail", "每次命中平均迴避的傷害：{0}"); // 
			TryEditLocalization("messageBoxTitle-clipboardNoText", "剪貼簿匯入失敗"); // 
			TryEditLocalization("messageBoxTitle-clipConnectError", "剪貼簿連線失敗"); // 
			TryEditLocalization("messageBoxTitle-combatantRenameError", "輸入無效"); // 
			TryEditLocalization("messageBoxTitle-ctBenchComplete", "完成"); // 
			TryEditLocalization("messageBoxTitle-ctBenchInvalid", "選擇無效"); // 
			TryEditLocalization("messageBoxTitle-cullHistory", "清理歷史紀錄"); // 
			TryEditLocalization("messageBoxTitle-customTriggerDeleteMultiple", "刪除多個觸發器？"); // 
			TryEditLocalization("messageBoxTitle-duplicatePlugin", "重複的插件"); // 
			TryEditLocalization("messageBoxTitle-eq2FolderWizard", "偵測到的 EQ2 資料夾"); // 
			TryEditLocalization("messageBoxTitle-eq2NotFound", "無法確認選擇的資料夾"); // 
			TryEditLocalization("messageBoxTitle-error", "錯誤"); // 
			TryEditLocalization("messageBoxTitle-exFilePrefixBlank", "DoFileCommands 頻道前綴"); // 
			TryEditLocalization("messageBoxTitle-exportNoEncounters", "沒有可匯出的內容"); // 
			TryEditLocalization("messageBoxTitle-fatalUnhandledException", "嚴重錯誤 - 未處理的例外狀況"); // 
			TryEditLocalization("messageBoxTitle-feedbackFail", "意見未送出"); // 
			TryEditLocalization("messageBoxTitle-feedbackNoConnect", "無法連線到意見回報伺服器"); // 
			TryEditLocalization("messageBoxTitle-feedbackNoSend", "傳送意見資料失敗"); // 
			TryEditLocalization("messageBoxTitle-feedbackWarning", "意見回報警告"); // 
			TryEditLocalization("messageBoxTitle-fileError", "檔案無法使用"); // 
			TryEditLocalization("messageBoxTitle-ftpTestFail", "測試未完成"); // 
			TryEditLocalization("messageBoxTitle-ftpTestSuccess", "測試完成"); // 
			TryEditLocalization("messageBoxTitle-getPluginsApplied", "插件已套用"); // 
			TryEditLocalization("messageBoxTitle-getPluginsApplyFail", "插件載入失敗"); // 
			TryEditLocalization("messageBoxTitle-getPluginsApplyFail2", "套用插件時發生錯誤"); // 
			TryEditLocalization("messageBoxTitle-getPluginsError1", "取得插件清單時發生錯誤"); // 
			TryEditLocalization("messageBoxTitle-getPluginsUnknownFile", "未知的檔案類型"); // 
			TryEditLocalization("messageBoxTitle-historyDatabase", "歷史資料庫"); // 
			TryEditLocalization("messageBoxTitle-htmlNoFileAccess", "拒絕存取檔案"); // 
			TryEditLocalization("messageBoxTitle-importAbort", "要中止嗎？"); // 
			TryEditLocalization("messageBoxTitle-importFail", "解析失敗"); // 
			TryEditLocalization("messageBoxTitle-importParseError", "解析失敗"); // 
			TryEditLocalization("messageBoxTitle-invalidRegex", "無效的正規表示式"); // 
			TryEditLocalization("messageBoxTitle-loadError", "載入錯誤"); // 
			TryEditLocalization("messageBoxTitle-localSecurityPolicy", "安全性例外"); // 
			TryEditLocalization("messageBoxTitle-noFileFound", "找不到檔案"); // 
			TryEditLocalization("messageBoxTitle-noPluginPath", "瀏覽路徑無效"); // 
			TryEditLocalization("messageBoxTitle-odbcDropTables", "移除 ACT ODBC 資料庫"); // 
			TryEditLocalization("messageBoxTitle-odbcHackError", "無法新增 ODBC 修正規則"); // 
			TryEditLocalization("messageBoxTitle-odbcQueryError", "ODBC 連線查詢失敗"); // 
			TryEditLocalization("messageBoxTitle-openLogWizard", "偵測到的日誌檔"); // 
			TryEditLocalization("messageBoxTitle-openLogWizardNoFolder", "沒有 logs 資料夾"); // 
			TryEditLocalization("messageBoxTitle-openLogWizardNoLogs", "找不到日誌檔"); // 
			TryEditLocalization("messageBoxTitle-playerRemoveError", "沒有選擇"); // 
			TryEditLocalization("messageBoxTitle-pluginCompileError", "編譯錯誤"); // 
			TryEditLocalization("messageBoxTitle-pluginImageError", "映像格式錯誤"); // 
			TryEditLocalization("messageBoxTitle-pluginInitFail", "插件初始化失敗"); // 
			TryEditLocalization("messageBoxTitle-pluginInvalid", "無效的插件"); // 
			TryEditLocalization("messageBoxTitle-pluginWizTitleError", "無法取得插件標題"); // 
			TryEditLocalization("messageBoxTitle-removePlugin", "要移除插件嗎？"); // 
			TryEditLocalization("messageBoxTitle-restartAct", "重新啟動"); // 
			TryEditLocalization("messageBoxTitle-searchResults", "搜尋完成"); // 
			TryEditLocalization("messageBoxTitle-serverStartError", "無法啟動伺服器"); // 
			TryEditLocalization("messageBoxTitle-sortingColumnError", "沒有選擇任何項目"); // 
			TryEditLocalization("messageBoxTitle-spellTimerDeleteMultiple", "刪除多個技能計時器？"); // 
			TryEditLocalization("messageBoxTitle-startupLogError", "載入上一個日誌檔時發生錯誤"); // 
			TryEditLocalization("messageBoxTitle-startupWizEQ2", "EQ2？"); // 
			TryEditLocalization("messageBoxTitle-startupWizFF14", "FFXIV？"); // 
			TryEditLocalization("messageBoxTitle-startupWizManualSelect", "選擇日誌檔"); // 
			TryEditLocalization("messageBoxTitle-startupWizParserWarn", "插件事件使用中"); // 
			TryEditLocalization("messageBoxTitle-unblock", "要解除檔案封鎖嗎？"); // 
			TryEditLocalization("messageBoxTitle-unblockFail", "解除封鎖失敗"); // 
			TryEditLocalization("messageBoxTitle-updateAct", "要更新嗎？"); // 
			TryEditLocalization("messageBoxTitle-updateCheckFail", "ACT 版本檢查失敗"); // 
			TryEditLocalization("messageBoxTitle-updateError", "更新時發生錯誤"); // 
			TryEditLocalization("messageBoxTitle-viewLogsDisabled", "日誌記錄已停用"); // 
			TryEditLocalization("messageBoxTitle-xmlPrefError", "XML 偏好設定錯誤"); // 
			TryEditLocalization("messageboxTitle-xmlShareError", "新增 XML 分享時發生錯誤"); // 
			TryEditLocalization("messageBoxTitle-xmlShareError", "解析 XML 分享時發生錯誤"); // 
			TryEditLocalization("messageBoxTitle-xmlSnippetError", "新增 XML 分享時發生錯誤"); // 
			TryEditLocalization("messageBoxTitle-xmlSubsImportQuestion", "XML 訂閱"); // 
			TryEditLocalization("messageBoxTitle-xmlSubsUpdatesComplete", "更新完成"); // 
			TryEditLocalization("messageBox-updateAct", "這會關閉程式並開始更新。\n要繼續嗎？"); // 
			TryEditLocalization("messageBox-updateCheckFail", "無法從網路取得版本資訊。\n"); // 
			TryEditLocalization("messageBox-xmlPrefLoadError", "XML 設定檔可能已損壞或無法使用。請考慮從「設定匯入／匯出」選項載入備份。"); // 
			TryEditLocalization("messageBox-xmlReadError", "解析 XML 設定時發生錯誤：第 {0} 行（{1}）\n{2}\n\n將嘗試使用預設設定"); // A non-syntax error when reading XML setting files
			TryEditLocalization("messageBox-xmlSyntaxError", "XML 設定檔可能已損壞或無法使用，適用的部分將載入預設值。\n{0}"); // The XML file was not parsable
			TryEditLocalization("notifText-clipboardReadFail", "無法從剪貼簿取得文字..."); // 
			TryEditLocalization("notifText-oldSslError", "這個版本的 Windows 無法建立下載插件／更新所需的安全通道，你需要手動下載這個檔案。\n\n要用預設瀏覽器開啟檔案下載頁面嗎？"); // 
			TryEditLocalization("notifText-ongoingDownload", "有一個下載花費的時間比預期更久。"); // 
			TryEditLocalization("notifText-unknownAssembly", "下列組件無法辨識。如果它們是插件或來自插件，應該刪除或移到其他資料夾，以免發生「版本錯誤」的載入問題。\n\n{0}"); // 
			TryEditLocalization("notifText-UnzipError", "下列檔案無法解壓縮：{0}"); // 
			TryEditLocalization("notifText-windowOutOfBounds", "{0}（{1}）位於所有螢幕範圍之外，無法還原到原本的位置／大小。"); // 
			TryEditLocalization("notifText-xmlShareAdded", "已將來自（{1}）的（{0}）新增到 ACT。"); // 
			TryEditLocalization("notifText-xmlShareDetected", "在日誌檔中偵測到來自（{1}）的（{0}）。\n\n要匯入到 ACT 嗎？\n\n\n\n\n[也可以在「選項」→「設定匯入／匯出」→「XML 分享片段」中找到]"); // 
			TryEditLocalization("notifText-xmlSnippetError", "匯入這個 XML 片段時發生非預期的錯誤。\n\n{0}"); // 
			TryEditLocalization("notifText-xmlSnippetIncomplete", "分享的 XML 似乎缺少匯入所需的屬性"); // 
			TryEditLocalization("notifText-xmlSnippetNotHandled", "這個 XML 片段沒有被標記為已處理。這種分享類型是否需要插件？"); // 
			TryEditLocalization("notifTitle-clipboardReadFail", "剪貼簿錯誤"); // 
			TryEditLocalization("notifTitle-imageSaveException", "無法儲存圖片。"); // 
			TryEditLocalization("notifTitle-oldSslError", "無法下載"); // 
			TryEditLocalization("notifTitle-ongoingDownload", "下載進行中（{0}%）"); // 
			TryEditLocalization("notifTitle-unknownAssembly", "ACT 資料夾中有無法辨識的組件。（按「顯示」開啟資料夾）"); // 
			TryEditLocalization("notifTitle-UnzipError", "解壓縮錯誤"); // 
			TryEditLocalization("notifTitle-webserverError", "網頁伺服器錯誤"); // 
			TryEditLocalization("notifTitle-webserverException", "網頁伺服器已關閉"); // 
			TryEditLocalization("notifTitle-windowOutOfBounds", "視窗超出畫面範圍"); // 
			TryEditLocalization("notifTitle-xmlShareAdded", "ACT XML 分享"); // 
			TryEditLocalization("notifTitle-xmlSnippetError", "XML 分享錯誤"); // 
			TryEditLocalization("notifTitle-xmlSnippetIncomplete", "XML 分享不完整"); // 
			TryEditLocalization("notifTitle-xmlSnippetNotHandled", "XML 分享未處理"); // 
			TryEditLocalization("opColorFont", "色彩與字型設定"); // 
			TryEditLocalization("opColorGraphing", "圖表"); // 
			TryEditLocalization("opColorMisc", "其他"); // 
			TryEditLocalization("opColorUserInterface", "主要使用者介面"); // 
			TryEditLocalization("opDataCorrection", "資料修正"); // 
			TryEditLocalization("opDataCorrectionMisc", "其他"); // 
			TryEditLocalization("opDataCorrectionRedirect", "技能重新導向"); // 
			TryEditLocalization("opDataCorrectionRename", "戰鬥單位改名"); // 
			TryEditLocalization("opEncCulling", "戰鬥清理"); // 
			TryEditLocalization("opFileHTML", "產生 HTML 檔案"); // 
			TryEditLocalization("opGraphing", "圖表"); // 
			TryEditLocalization("opImportExport", "設定匯入／匯出"); // 
			TryEditLocalization("opMainTable", "主表格／戰鬥"); // 
			TryEditLocalization("opMainTableGen", "一般"); // 
			TryEditLocalization("opMiniParse", "迷你統計視窗"); // 
			TryEditLocalization("opMisc", "其他"); // Options tab treeview
			TryEditLocalization("opOutputDisplay", "輸出顯示"); // 
			TryEditLocalization("opSelectiveParsing", "選擇性解析"); // 
			TryEditLocalization("opSound", "音效設定"); // 
			TryEditLocalization("opSoundTts", "文字轉語音"); // 
			TryEditLocalization("opTableAttackType", "攻擊類型檢視選項"); // 
			TryEditLocalization("opTableCombatant", "戰鬥單位檢視選項"); // 
			TryEditLocalization("opTableDamageType", "傷害類型檢視選項"); // 
			TryEditLocalization("opTableEncounter", "戰鬥檢視選項"); // 
			TryEditLocalization("opTableZone", "區域檢視選項"); // 
			TryEditLocalization("opTextExports", "文字匯出設定"); // 
			TryEditLocalization("opWebServer", "ACT 網頁伺服器"); // 
			TryEditLocalization("opXmlShare", "XML 分享片段"); // 
			TryEditLocalization("opXmlSubs", "XML 設定訂閱"); // 
			TryEditLocalization("sliderText-badPluginLocation", "{0} 不應該從 ACT 的安裝資料夾載入，這可能造成檔案鎖定或其他難以診斷的問題。請把它移到子資料夾或其他位置，例如 %APPDATA%\\Advanced Combat Tracker\\Plugins\\。"); // 
			TryEditLocalization("sliderText-logFileTimeError", "這個日誌檔不適用於目前的解析插件。（無法讀取時間戳記）\n\n請確認你啟用的是正確的解析插件，而且*只*啟用一個解析插件。"); // 
			TryEditLocalization("sliderText-oldLog", "目前開啟的日誌檔已經超過一週沒有修改。請確認遊戲中已開啟 /log，並且選擇了正確的日誌檔。"); // 
			TryEditLocalization("sliderText-pluginRestart", "請重新啟動 ACT，以套用新的插件載入順序。"); // 
			TryEditLocalization("sliderTitle-badPluginLocation", "插件位置不正確"); // 
			TryEditLocalization("sliderTitle-oldLog", "舊的日誌檔"); // 
			TryEditLocalization("tooltip-regexWildcardWarn", "沒有必要時，請小心使用 .* 這類萬用字元。"); // 
			TryEditLocalization("trayButton-benchShow", "顯示效能測試"); // 
			TryEditLocalization("trayButton-continue", "繼續"); // 
			TryEditLocalization("trayButton-ignore", "暫時忽略"); // 
			TryEditLocalization("trayButton-ignoreRestart", "忽略"); // 
			TryEditLocalization("trayButton-never", "不再詢問"); // 
			TryEditLocalization("trayButton-no", "否"); // 
			TryEditLocalization("trayButton-notNow", "現在不要"); // 
			TryEditLocalization("trayButton-ok", "確定"); // 
			TryEditLocalization("trayButton-openActLog", "開啟錯誤紀錄"); // 
			TryEditLocalization("trayButton-openLogs", "開啟日誌資料夾"); // 
			TryEditLocalization("trayButton-restartAct", "重新啟動"); // 
			TryEditLocalization("trayButton-skip", "略過"); // 
			TryEditLocalization("trayButton-yes", "是"); // 
			TryEditLocalization("trayText-ctBench2", "自訂觸發器的日誌解析已經落後 10 秒。你可能需要在「選項」頁面增加自訂觸發器執行緒，或最佳化目前的自訂觸發器以提高效率。\n\n要開啟自訂觸發器效能測試，找出有問題的自訂觸發器嗎？"); // 
			TryEditLocalization("trayText-encClearGcCollect", "已配置記憶體差異 {0:0,0} 位元組"); // 
			TryEditLocalization("trayText-eventExceptions1", "在過去一分鐘內，下列插件在事件處理程式中引發了例外狀況：\n"); // 
			TryEditLocalization("trayText-eventExceptions2", "{0} [{1} 次]"); // 
			TryEditLocalization("trayText-findZoneBusy", "在日誌檔中尋找區域名稱似乎花了很久的時間。要略過掃描嗎？\n\n{0} {1:0,0} 位元組"); // 
			TryEditLocalization("trayText-globalMutex", "已經有另一個 ACT 正在執行。請關閉所有執行中的 ACT，再重新啟動 ACT。\n\n在命令列參數加上\n-skipmutex 可以停用這個警告；加上 -onlyone 可以阻止開啟新的執行個體。"); // 
			TryEditLocalization("trayText-LinuxConfigurationErrors", "部分 Linux 使用者因為一項被視為「無法辨識」的 app.config 設定，無法在 ACT 中進行網路請求。這項設定是用來支援高 DPI 螢幕，其他情況下並不需要。\n\n要移除這項設定嗎？"); // 
			TryEditLocalization("trayText-parsingBusy", "日誌行解析已經落後 10 秒。可能有訂閱 BeforeLogLine/OnLogLine 的插件以同步方式處理，花了太多時間。"); // 
			TryEditLocalization("trayText-restartACT", "必須重新啟動 ACT 才能完成變更。\n\n{0}"); // 
			TryEditLocalization("trayText-xmlPrefErrorCount", "載入設定時發生 {0} 個錯誤。\n如果你剛更換 ACT 版本，這些錯誤可能是 ACT 設定名稱／位置改變造成的一次性結果。"); // 
			TryEditLocalization("trayTitle-ctBench", "自訂觸發器處理落後"); // 
			TryEditLocalization("trayTitle-eventUnhandledException", "事件處理程式發生未處理的例外狀況"); // 
			TryEditLocalization("trayTitle-findZoneBusy", "正在掃描日誌檔"); // 
			TryEditLocalization("trayTitle-globalMutex", "多個執行個體"); // 
			TryEditLocalization("trayTitle-LinuxConfigurationErrors", "WebRequest 例外狀況"); // 
			TryEditLocalization("trayTitle-parsingBusy", "日誌解析處理落後"); // 
			TryEditLocalization("trayTitle-restartAct", "需要重新啟動 ACT"); // 
			TryEditLocalization("trayTitle-unhandledException", "ACT 發生未處理的例外狀況"); // 
			TryEditLocalization("trayTitle-updateAvailable", "ACT 有可用的更新"); // 
			TryEditLocalization("trayTitle-xmlPrefErrorCount", "設定載入錯誤"); // 
			TryEditLocalization("ttOptionsXmlShare-invalidXml", "XML 無效：請用這個欄位貼上 XML 分享文字"); // 
			TryEditLocalization("ttOptionsXmlShare-noName", "必須輸入名稱"); // 
			TryEditLocalization("ttOptionsXmlShare-xmlMissingAttributes", "分享的 XML 似乎缺少匯入所需的屬性"); // 
			TryEditLocalization("tts-commandTest", "指令名稱"); // 
			TryEditLocalization("tts-spellExpired", "{0} 到期"); // Text to Speech: SpellName expired
			TryEditLocalization("tts-spellExpiredTest", "技能名稱 到期"); // 
			TryEditLocalization("tts-spellStarted", "{0} 開始"); // Text to Speech: SpellName started
			TryEditLocalization("tts-spellStartedTest", "技能名稱 開始"); // 
			TryEditLocalization("tts-spellWarning", "{0} 警告"); // Text to Speech: SpellName warning
			TryEditLocalization("tts-spellWarningTest", "技能名稱 警告"); // 
			TryEditLocalization("ui-customTriggerSearch", "自訂觸發器執行緒"); // Search terms for the Options tab to show Custom Trigger thread count
			TryEditLocalization("uiFormActMain-Title0", "{0}{1}Advanced Combat Tracker{2} - {3} - 日誌時間：{4}（估計 {5}）"); // 
			TryEditLocalization("uiFormActMain-Title1", "*戰鬥中* "); // Shown on the titlebar
			TryEditLocalization("uiFormActMain-Title2a", "日誌活動中"); // 
			TryEditLocalization("uiFormActMain-Title2b", "日誌閒置"); // 
			TryEditLocalization("uiFormActMain-Title3", "[匯出中]"); // 
			TryEditLocalization("uiFormActMain-Title4", "[匯入中]"); // 
			TryEditLocalization("uiFormAvoidanceReport-avoidCount", "次數"); // 
			TryEditLocalization("uiFormAvoidanceReport-avoidCount2", "迴避次數"); // 
			TryEditLocalization("uiFormAvoidanceReport-avoidDamage", "平均迴避的傷害"); // 
			TryEditLocalization("uiFormAvoidanceReport-avoidLabel", "[{4}] {0} 的 {1} 對 {2} = 平均 {3:0}"); // vs = verses, Avg = average
			TryEditLocalization("uiFormAvoidanceReport-avoidTitle", "{0} 的其他迴避報告（點選一列檢視詳細資料）"); // 
			TryEditLocalization("uiFormAvoidanceReport-avoidTitle2", "{0} 的迴避報告（點選一列檢視詳細資料）"); // 
			TryEditLocalization("uiFormAvoidanceReport-avoidType", "類型"); // 
			TryEditLocalization("uiFormAvoidanceReport-noDamage", "無傷害（Stoneskin）"); // 
			TryEditLocalization("uiFormAvoidanceReport-percAvoids", "佔迴避 %"); // 
			TryEditLocalization("uiFormAvoidanceReport-percSwings", "佔攻擊 %"); // 
			TryEditLocalization("uiFormAvoidanceReport-specialTitle", "{0} 的特殊攻擊報告"); // 
			TryEditLocalization("uiFormAvoidanceReport-swings", "攻擊次數"); // 
			TryEditLocalization("uiFormAvoidanceReport-total", "總計"); // 
			TryEditLocalization("uiFormByCombatantLookup-title", "{0} 依戰鬥單位細分"); // 
			TryEditLocalization("uiFormCustomTriggerBenchmark-bench1", "<效能測試>"); // 
			TryEditLocalization("uiFormCustomTriggerBenchmark-benchBaseline", "<基準效能測試...>"); // 
			TryEditLocalization("uiFormCustomTriggerBenchmark-lineCount", "這場戰鬥有 {0:#,0} 行日誌。"); // 
			TryEditLocalization("uiFormEncounterVcr-currentHealth", "目前生命值：{0:0.00%}（共 {1:#,0}）"); // 
			TryEditLocalization("uiFormEncounterVcr-damageTaken", "承受傷害：{0:0.00%}（共 {1:#,0}）"); // 
			TryEditLocalization("uiFormEncounterVcr-healingTaken", "受到治療：{0:0.00%}（共 {1:#,0}）"); // 
			TryEditLocalization("uiFormEncounterVcr-linked", "已連結 @ T+{0}"); // 
			TryEditLocalization("uiFormEncounterVcr-paused", "已暫停 @ T+{0}"); // 
			TryEditLocalization("uiFormEncounterVcr-play", "播放 @ T+{0}"); // 
			TryEditLocalization("uiFormEncounterVcr-play4", "4 倍速播放 @ T+{0}"); // 
			TryEditLocalization("uiFormEncounterVcr-rewind", "倒轉 @ T+{0}"); // 
			TryEditLocalization("uiFormExportFormat-edit", "直接編輯"); // 
			TryEditLocalization("uiFormExportFormat-noSelection", "尚未選擇元素"); // 
			TryEditLocalization("uiFormExportFormat-save", "儲存"); // 
			TryEditLocalization("uiFormGetPlugins-headerLabel", "插件說明（新增：{1} - 修改：{2} {3}）"); // 
			TryEditLocalization("uiFormImportProgress-batchStep", "批次 {0} / {1}"); // 
			TryEditLocalization("uiFormImportProgress-complete", "作業完成"); // 
			TryEditLocalization("uiFormImportProgress-importStats", "{0:#,0} 秒\n{1:#,0}\n每秒 {2:#,0}\n{3:#,0} k\n{4:#,0} k/s"); // 
			TryEditLocalization("uiFormImportProgress-progressPerc", "進度：{0}%"); // 
			TryEditLocalization("uiFormImportProgress-timeElapsed", "作業經過時間：{0:#,0} 秒\n"); // 
			TryEditLocalization("uiFormMiniParse-switchTooltip", "切換文字與圖表模式"); // 
			TryEditLocalization("uiFormMiniParse-title", "迷你統計"); // 
			TryEditLocalization("uiFormMiniParse-titleCombat", "迷你統計 - *戰鬥中*"); // 
			TryEditLocalization("uiFormMiniParse-valueTooltip", "值：{0:0} Y：{1}"); // 
			TryEditLocalization("uiFormPerformanceWizard-advanced", "進階"); // 
			TryEditLocalization("uiFormPerformanceWizard-simple", "簡易"); // 
			TryEditLocalization("uiFormResistsDeathReport-deathLegend", "時間：傷害（傷害 - 治療）[傷害總計]\n"); // 
			TryEditLocalization("uiFormResistsDeathReport-deathTitle", "死亡報告"); // 
			TryEditLocalization("uiFormResistsDeathReport-reportCopyLeft", "點擊複製到左側...\n"); // 
			TryEditLocalization("uiFormSpellRecastCalc-delaysLabel", "已勾選的間隔： "); // 
			TryEditLocalization("uiFormSpellRecastCalc-title", "技能冷卻計算 - {0} -> {1}"); // 
			TryEditLocalization("uiFormSpellTimers-displayRemaining", "{0:00}分 {1:00}秒{2}"); // 01m 30s
			TryEditLocalization("uiFormSpellTimers-displayTooltip", "{0}秒 - {1}"); // 12s - SpellName
			TryEditLocalization("uiFormSpellTimersPanel-optionsTooltip", "按右鍵開啟選項"); // 
			TryEditLocalization("uiFormSpellTimers-searchPH", "搜尋名稱或提示文字"); // Placeholder to show when textbox is empty
			TryEditLocalization("uiFormSqlQuery-connectionInfo", "伺服器版本：{0}，資料庫：{1}，資料來源：{2}"); // 
			TryEditLocalization("uiFormSqlQuery-rowsAffected", "\n{0} - 受影響的資料列：{1}"); // 
			TryEditLocalization("uiFormSqlQuery-tableCommitError", "\n{0} - {1} 發生下列錯誤：{2} -- 已忽略。"); // 0 = timestamp, 1 = table row text, 2 = error text
			TryEditLocalization("uiFormStartupWizard-eq2FolderFound", "已找到 EQ2 Logs 資料夾。"); // 
			TryEditLocalization("uiFormStartupWizard-eq2FolderFound2", "找不到 EQ2 Logs 資料夾。"); // 
			TryEditLocalization("uiFormStartupWizard-eq2FolderTitle", "選擇你的 EQ2 安裝資料夾"); // 
			TryEditLocalization("uiFormStartupWizard-loaded", "按這裡選擇你的遊戲對應的插件..."); // 
			TryEditLocalization("uiFormStartupWizard-loading", "請稍候..."); // 
			TryEditLocalization("uiFormStartupWizard-pluginInfo", "新增：{1} - 修改：{2} {3}"); // 
			TryEditLocalization("uiFormStartupWizard-pluginLog", "插件已選擇日誌檔。"); // 
			TryEditLocalization("uiFormStartupWizard-pluginLog2", "日誌檔狀態不明，插件之後可能會重新產生。"); // 
			TryEditLocalization("uiFormTimeLine-alignType1", "我方"); // 
			TryEditLocalization("uiFormTimeLine-alignType2", "敵方"); // 
			TryEditLocalization("uiFormTimeLine-classType1", "坦克"); // 
			TryEditLocalization("uiFormTimeLine-classType2", "治療"); // 
			TryEditLocalization("uiFormTimeLine-classType3", "近戰 DPS"); // 
			TryEditLocalization("uiFormTimeLine-classType4", "其他 DPS"); // 
			TryEditLocalization("uiFormTimeLine-title1", "時間軸 - {0} {1:0.00}%"); // 
			TryEditLocalization("uiFormTimeLine-title2", "時間軸"); // 
			TryEditLocalization("uiFormTimeLine-toolTipError", "這個提示太大了，請按滑鼠中鍵另外檢視。"); // 
			TryEditLocalization("uiFormUpdater-checking", "正在從網路檢查版本..."); // 
			TryEditLocalization("uiFormUpdater-download1", "正在下載更新...連線中..."); // 
			TryEditLocalization("uiFormUpdater-download2", "正在下載更新：{0:#,0} / {1:#,0} KB。"); // 
			TryEditLocalization("uiFormUpdater-download3", "正在下載更新：已讀取 {0:#,0} KB..."); // 
			TryEditLocalization("uiFormUpdater-download4", "下載完成。按「更新」繼續。"); // 
			TryEditLocalization("uiFormUpdater-downloadError", "更新時發生錯誤：\n"); // 
			TryEditLocalization("uiFormUpdater-noUpdates", "沒有可用的更新。"); // 
			TryEditLocalization("uiFormUpdater-updateAvailable", "有新版本 {0} 可以更新。\n按「下載」取得。"); // 
			TryEditLocalization("uiIoImportClip-clipStatus", "Windows 剪貼簿中有 {0:#,0} 個字元。"); // 
			TryEditLocalization("uiIoImportClip-noText", "剪貼簿中沒有文字資料。"); // 
			TryEditLocalization("uiIoXmlFile-exportCanceled", "已取消匯出..."); // 
			TryEditLocalization("uiIoXmlFile-exportComplete", "已完成匯出到 {0}。\n經過 {1:0} 秒。"); // 
			TryEditLocalization("uiIoXmlFile-exporting", "正在匯出 XML...\n請稍候..."); // 
			TryEditLocalization("uiLoading-init10", "InitACT 10...（設定日誌檔，掃描區域／名稱資訊）"); // 
			TryEditLocalization("uiLoading-init11", "InitACT 11...（設定資料物件）"); // 
			TryEditLocalization("uiLoading-init12", "InitACT 12...（掃描從網路下載而被封鎖的檔案）"); // 
			TryEditLocalization("uiLoading-init13", "InitACT 13...（設定處理器親和性）"); // 
			TryEditLocalization("uiLoading-init14", "InitACT 14...（初始化主表格樣式）"); // 
			TryEditLocalization("uiLoading-init15", "InitACT 15...（驗證欄位與匯出變數）"); // 
			TryEditLocalization("uiLoading-init16", "InitACT 16...（啟動日誌監看）"); // 
			TryEditLocalization("uiLoading-init17", "InitACT 17...（重設分頁檢視）"); // 
			TryEditLocalization("uiLoading-init18", "InitACT 18...（重設下拉選單樣式，檢查解析事件）"); // 
			TryEditLocalization("uiLoading-init19", "InitACT 19...（檢查更新，設定初始檢視狀態）"); // 
			TryEditLocalization("uiLoading-init20", "InitACT 20...（檢查插件）"); // 
			TryEditLocalization("uiLoading-init21", "InitACT 21...（設定歷史資料庫）"); // 
			TryEditLocalization("uiLoading-init22", "InitACT 22...（檢查 ACT 資料夾、XML 訂閱）"); // 
			TryEditLocalization("uiLoading-init23", "InitACT 23...（檢查設定備份）"); // 
			TryEditLocalization("uiLoading-initExit", "結束 InitACT..."); // 
			TryEditLocalization("ui-loadingPlugin", "正在載入插件 {0}..."); // Shown during InitACT
			TryEditLocalization("uiOpMisc-logPaused", "解析已暫停..."); // 
			TryEditLocalization("uiOpMisc-logPosition1", "正在讀取 {0}\n目前位置：{1:0,0}。"); // Shown in the Misc options panel
			TryEditLocalization("uiOpMisc-logPosition2a", " （落後 {0} 行。）"); // 
			TryEditLocalization("uiOpMisc-logPosition3", " （自訂觸發器落後 {0} 行。）"); // 
			TryEditLocalization("uiOpMisc-logPosition4", "\n正在同步附屬檔案： "); // 
			TryEditLocalization("uiOpMisc-logResumed", "解析已繼續..."); // 
			TryEditLocalization("uiOptionsImportExport-xmlConverted", "XML 已轉換。上方內容可以複製成 ACT 設定片段來貼上。"); // 
			TryEditLocalization("uiOptionsOdbc-connectSuccess", "ODBC 連線成功"); // 
			TryEditLocalization("uiOptionsOdbc-tableCreated", "已成功建立「{0}」。"); // 
			TryEditLocalization("uiOptionsOdbc-tableDropped", "已成功刪除「{0}」。"); // 
			TryEditLocalization("uiOptionsOdbc-tableValidated", "已成功驗證「{0}」。"); // 
			TryEditLocalization("uiOptions-searchDefault", "搜尋選項..."); // What is shown in the searchbox when empty
			TryEditLocalization("uiOptionsSound-soundMethod", "音效方式："); // 
			TryEditLocalization("uiOptionsSound-ttsMethod", "TTS 方式："); // 
			TryEditLocalization("uiOptionsXmlShare-customEntry", "* 自訂項目 *"); // 
			TryEditLocalization("uiOptionsXmlShare-pasteHere", "（在這裡貼上 XML）"); // 
			TryEditLocalization("uiOpWebServer-sessionStats", "本次統計 | 過去 10 秒\n收到 {0:#,0} 位元組 | 收到 {3:0.00} KB/s\n送出 {1:#,0} 位元組 | 送出 {4:0.00} KB/s\n{2} 個不同的用戶端 | {5} 個不同的用戶端"); // 
			TryEditLocalization("uiPlugins-fileDetails", "{3}\n{0,0} 位元組，最後修改：{1} - {2}"); // 
			TryEditLocalization("ui-ReadLogClosed", "日誌檔已關閉。"); // 
			TryEditLocalization("ui-ReadLogException", "系統訊息：{0}"); // ReadLog throws an exception, this is displayed in the Options tab
			TryEditLocalization("ui-ReadLogPaused", "解析已暫停..."); // 
			TryEditLocalization("ui-ReadLogResumed", "解析已繼續..."); // 
			TryEditLocalization("ui-spellTimerTooltip", "{0} - {1} 秒。"); // Abbreviated 's.' stands for seconds.
			TryEditLocalization("ui-tableColumnError", "錯誤"); // Message shown in the main table when a cell's data provider throws an exception
			TryEditLocalization("uiText-actExport1", "匯出中..."); // 
			TryEditLocalization("uiText-actExport2", "已匯出 {0}。"); // 
			TryEditLocalization("uiText-actExportError1", "檔案錯誤：{0}"); // 
			TryEditLocalization("uiText-actExportError2", "非預期的錯誤：{0}"); // 
			TryEditLocalization("uiText-actExportError3", "解析 ACT/XML 檔案時發生錯誤：第幾行 #"); // 
			TryEditLocalization("uiText-actExportError4", "ACT 檔案已損壞，可能是不相容的版本。\n"); // 
			TryEditLocalization("uiText-assemblyReport1", "\nACT 組件："); // 
			TryEditLocalization("uiText-assemblyReport2", "\n插件組件："); // 
			TryEditLocalization("uiText-assemblyReport3", "\n其他組件："); // 
			TryEditLocalization("uiText-clipConnectDisc", "未連線。"); // 
			TryEditLocalization("uiText-clipConnectError1", "IP／連接埠的格式無效。"); // 
			TryEditLocalization("uiText-clipConnectFail", "連線失敗。"); // 
			TryEditLocalization("uiText-clipConnectStart1", "正在嘗試連線..."); // 
			TryEditLocalization("uiText-clipConnectStart2", "已連線到 {0}:{1}。"); // 
			TryEditLocalization("uiText-customTriggerClear", "清除項目"); // 
			TryEditLocalization("uiText-customTriggerColLogLine", "日誌行"); // 
			TryEditLocalization("uiText-customTriggerColTimeStamp", "時間戳記"); // 
			TryEditLocalization("uiText-customTriggerCopy1", "複製搜尋結果"); // 
			TryEditLocalization("uiText-customTriggerCopy2", "複製選取範圍"); // 
			TryEditLocalization("uiText-customTriggerCopy3", "全部複製"); // 
			TryEditLocalization("uiText-customTriggerFindNext", "找下一個"); // 
			TryEditLocalization("uiText-customTriggerFindPrev", "找上一個"); // 
			TryEditLocalization("uiText-customTriggerSearch", "搜尋觸發過的日誌行..."); // 
			TryEditLocalization("uiText-customTriggerSearchRegex", "以正規表示式搜尋"); // 
			TryEditLocalization("uiText-customTriggerSearchText", "以文字搜尋"); // 
			TryEditLocalization("uiText-exitAct", "正在結束 ACT..."); // 
			TryEditLocalization("uiText-htmlComplete", "已完成匯出到 {0}。\n經過 {1} 秒。"); // 
			TryEditLocalization("uiText-htmlGen", "正在產生 HTML...\n"); // 
			TryEditLocalization("uiText-htmlWrite", "正在將 HTML 寫入檔案..."); // 
			TryEditLocalization("uiText-odbcCalc", "已在 {1} 秒內算出 {0} 的資料。"); // 
			TryEditLocalization("uiText-odbcComplete", "ODBC 匯出已完成。\n經過 {0} 秒。\n{1} 個錯誤。"); // 
			TryEditLocalization("uiText-odbcComplete2", "  錯誤說明請參考「一般選項」分頁的 ODBC 區段。"); // 
			TryEditLocalization("uiText-odbcGen1", "{0}，{1}。\n正在產生 SQL..."); // 
			TryEditLocalization("uiText-odbcGen2", "{0}，{1}。\n正在產生 SQL... {2}%"); // 
			TryEditLocalization("uiText-odbcGen3", "{0}，{1}。\n正在產生 SQL... {2}% | {3}%"); // 
			TryEditLocalization("uiText-odbcGen4", "{0}，{1}。\n正在產生 SQL... {2}% | {3}% | {4}%"); // 
			TryEditLocalization("uiText-odbcSending", "{0}，{1}。\n正在將 SQL 傳送到資料來源... {2}%"); // 
			TryEditLocalization("uiText-odbcSent", "已在 {2} 秒內為 {1} 送出 {0:0,0} 個 SQL 指令。"); // 
			TryEditLocalization("uiText-odbcSent2", "已在 {3} 秒內以 {1} 個指令為 {2} 送出 {0:0,0} 列。"); // 
			TryEditLocalization("uiText-pluginDefaultLabel", "沒有狀態"); // 
			TryEditLocalization("uiText-pluginEnabled", "已啟用"); // 
			TryEditLocalization("uiText-pluginInfoParts1", "檔案名稱： "); // 
			TryEditLocalization("uiText-pluginInfoParts10", "註解： "); // 
			TryEditLocalization("uiText-pluginInfoParts2", "原始檔名： "); // 
			TryEditLocalization("uiText-pluginInfoParts3", "檔案版本： "); // 
			TryEditLocalization("uiText-pluginInfoParts4", "產品版本： "); // 
			TryEditLocalization("uiText-pluginInfoParts5", "檔案描述： "); // 
			TryEditLocalization("uiText-pluginInfoParts6", "產品名稱： "); // 
			TryEditLocalization("uiText-pluginInfoParts7", "公司名稱： "); // 
			TryEditLocalization("uiText-pluginInfoParts8", "著作權： "); // 
			TryEditLocalization("uiText-pluginInfoParts9", "商標： "); // 
			TryEditLocalization("uiText-pluginInfoTitle1", "組件資訊：\n"); // 
			TryEditLocalization("uiText-pluginInfoTitle2", "原始碼檔資訊：\n"); // 
			TryEditLocalization("uiText-startupWizLogFileInfo", "{0}\\{1}\n檔案大小：{2:0,0}  最後修改：{3}"); // 
			TryEditLocalization("uiText-xmlSubsQueryInfo", "最後更新：{0} {1}"); // 
			TryEditLocalization("ui-webserverStatus", "伺服器狀態"); // 
			TryEditLocalization("webDesc-browse", "瀏覽 ACT 目前在記憶體中的所有表格。"); // 
			TryEditLocalization("webDesc-current", "目前進行中的戰鬥都在這裡。頁面每 5 秒重新整理一次。"); // 
			TryEditLocalization("webDesc-mini", "目前戰鬥的迷你視窗純文字畫面。頁面每 5 秒重新整理一次。"); // 
			TryEditLocalization("webDesc-timers", "檢視 ACT 目前追蹤中的技能計時器表格。頁面每 2 秒重新整理一次。"); // 
			TryEditLocalization("webText-actUi", "ACT 網頁介面"); // 
			TryEditLocalization("webText-browse", "瀏覽"); // 
			TryEditLocalization("webText-copyAll", "全部複製到剪貼簿"); // OBSOLETE
			TryEditLocalization("webText-currentEncounter", "目前戰鬥"); // 
			TryEditLocalization("webText-currentNoEncounter", "沒有戰鬥"); // 
			TryEditLocalization("webText-loading", "載入中..."); // 
			TryEditLocalization("webText-miniNoEncounter", "沒有戰鬥"); // 
			TryEditLocalization("webText-miniNoFormat", "尚未選擇文字格式"); // 
			TryEditLocalization("webText-reload", "重新載入"); // 
			TryEditLocalization("webText-timers", "技能計時器"); // 
			TryEditLocalization("webText-timersNormal", "一般檢視"); // 
			TryEditLocalization("webText-timersNoTimers", "沒有要顯示的技能計時器。"); // 
			TryEditLocalization("webText-timersSimple", "簡易檢視"); // 
			TryEditLocalization("webTitle-browse", "瀏覽 ACT 的戰鬥資料"); // 
			TryEditLocalization("webTitle-current", "目前戰鬥表格"); // 
			TryEditLocalization("webTitle-mini", "目前迷你視窗文字"); // 
			TryEditLocalization("webTitle-timers", "計時器視窗表格"); // 

		}
		public void DeInitPlugin()
		{
		}
	}
}

