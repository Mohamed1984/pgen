

using System; 
using System.Collections.Generic;
using System.Text;
using ActionList = System.Collections.Generic.SortedList<Parser.TOKENS, Parser.Action>;
using ErrorRoutine = Parser.ActionTable.ErrorRoutine; 
namespace Parser 
{
    class ActionTable
    {
        public ActionTable(SyntaxAnalyzer Sa)
        {
            ActionList newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 3  ));
						newActionList.Add(TOKENS._0 , new ShiftAction ( 4  ));
						actionTable[0] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new AcceptAction (   ));
						actionTable[1] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 6  ));
						newActionList.Add(TOKENS._0 , new ShiftAction ( 7  ));
						actionTable[2] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ErrorReduceAction ( Sa.OnErrGoal_8  ));
						newActionList.Add(TOKENS._2 , new ShiftAction ( 8  ));
						actionTable[3] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._1 , new ShiftAction ( 9  ));
						actionTable[4] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 11  ));
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP1_ProductionsSection  ));
						newActionList.Add(TOKENS._0 , new ShiftAction ( 12  ));
						actionTable[5] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._2 , new ShiftAction ( 13  ));
						actionTable[6] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._13 , new ShiftAction ( 14  ));
						actionTable[7] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorReduceAction ( Sa.OnErrRegExpDeclsSection_1  ));
						newActionList.Add(TOKENS._0 , new ErrorReduceAction ( Sa.OnErrRegExpDeclsSection_1  ));
						actionTable[8] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 17  ));
						newActionList.Add(TOKENS.Id , new ShiftAction ( 18  ));
						actionTable[9] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP7_Goal  ));
						newActionList.Add(TOKENS._0 , new ShiftAction ( 22  ));
						actionTable[10] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._2 , new ShiftAction ( 23  ));
						actionTable[11] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._15 , new ShiftAction ( 24  ));
						actionTable[12] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorReduceAction ( Sa.OnErrRegExpActionsSection_1  ));
						newActionList.Add(TOKENS._EOF , new ErrorReduceAction ( Sa.OnErrRegExpActionsSection_1  ));
						newActionList.Add(TOKENS._0 , new ErrorReduceAction ( Sa.OnErrRegExpActionsSection_1  ));
						actionTable[13] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 27  ));
						newActionList.Add(TOKENS._14 , new ShiftAction ( 28  ));
						actionTable[14] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 17  ));
						newActionList.Add(TOKENS.Id , new ShiftAction ( 18  ));
						newActionList.Add(TOKENS._2 , new ShiftAction ( 30  ));
						actionTable[15] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_RegExpDecls  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegExpDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_RegExpDecls  ));
						actionTable[16] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 31  ));
						actionTable[17] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._3 , new ShiftAction ( 32  ));
						actionTable[18] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP3_Goal  ));
						newActionList.Add(TOKENS._0 , new ShiftAction ( 35  ));
						actionTable[19] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP5_Goal  ));
						newActionList.Add(TOKENS._0 , new ShiftAction ( 37  ));
						actionTable[20] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP6_Goal  ));
						actionTable[21] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._28 , new ShiftAction ( 38  ));
						newActionList.Add(TOKENS._29 , new ShiftAction ( 39  ));
						newActionList.Add(TOKENS._33 , new ShiftAction ( 40  ));
						actionTable[22] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ErrorReduceAction ( Sa.OnErrProductionsSection_2  ));
						newActionList.Add(TOKENS._0 , new ErrorReduceAction ( Sa.OnErrProductionsSection_2  ));
						actionTable[23] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 44  ));
						newActionList.Add(TOKENS.Id , new ShiftAction ( 45  ));
						actionTable[24] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 27  ));
						newActionList.Add(TOKENS._2 , new ShiftAction ( 47  ));
						newActionList.Add(TOKENS._14 , new ShiftAction ( 28  ));
						actionTable[25] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegActions  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_RegActions  ));
						newActionList.Add(TOKENS._14 , new ReduceAction ( CreateP_RegActions  ));
						actionTable[26] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Code , new ShiftAction ( 49  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS._14 , new ReduceAction ( CreateP1_CodeBlock  ));
						actionTable[27] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Code , new ShiftAction ( 49  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS._14 , new ReduceAction ( CreateP1_CodeBlock  ));
						actionTable[28] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_RegExpDecls  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegExpDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_RegExpDecls  ));
						actionTable[29] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_RegExpDeclsSection  ));
						newActionList.Add(TOKENS._0 , new ReduceAction ( CreateP_RegExpDeclsSection  ));
						actionTable[30] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorReduceAction ( Sa.OnErrRegExpDecl_2  ));
						newActionList.Add(TOKENS.Id , new ErrorReduceAction ( Sa.OnErrRegExpDecl_2  ));
						newActionList.Add(TOKENS._2 , new ErrorReduceAction ( Sa.OnErrRegExpDecl_2  ));
						actionTable[31] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 53  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 54  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 55  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 56  ));
						actionTable[32] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP1_Goal  ));
						newActionList.Add(TOKENS._0 , new ShiftAction ( 37  ));
						actionTable[33] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP2_Goal  ));
						actionTable[34] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._28 , new ShiftAction ( 38  ));
						newActionList.Add(TOKENS._29 , new ShiftAction ( 39  ));
						actionTable[35] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP4_Goal  ));
						actionTable[36] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._28 , new ShiftAction ( 38  ));
						actionTable[37] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Code , new ShiftAction ( 59  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_CodeBlock  ));
						actionTable[38] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 65  ));
						newActionList.Add(TOKENS._30 , new ShiftAction ( 66  ));
						newActionList.Add(TOKENS._31 , new ShiftAction ( 67  ));
						newActionList.Add(TOKENS._32 , new ShiftAction ( 68  ));
						actionTable[39] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 72  ));
						actionTable[40] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 44  ));
						newActionList.Add(TOKENS.Id , new ShiftAction ( 45  ));
						newActionList.Add(TOKENS._2 , new ShiftAction ( 74  ));
						actionTable[41] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_ProductionDecls  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ProductionDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ProductionDecls  ));
						actionTable[42] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 76  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ProductionAttributeDecls  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_ProductionAttributeDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_ProductionAttributeDecls  ));
						newActionList.Add(TOKENS._17 , new ShiftAction ( 77  ));
						actionTable[43] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 78  ));
						actionTable[44] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._3 , new ShiftAction ( 79  ));
						actionTable[45] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegActions  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_RegActions  ));
						newActionList.Add(TOKENS._14 , new ReduceAction ( CreateP1_RegActions  ));
						actionTable[46] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_RegExpActionsSection  ));
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP_RegExpActionsSection  ));
						newActionList.Add(TOKENS._0 , new ReduceAction ( CreateP_RegExpActionsSection  ));
						actionTable[47] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegAction  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_RegAction  ));
						newActionList.Add(TOKENS._14 , new ReduceAction ( CreateP1_RegAction  ));
						actionTable[48] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS._14 , new ReduceAction ( CreateP_CodeBlock  ));
						actionTable[49] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegAction  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_RegAction  ));
						newActionList.Add(TOKENS._14 , new ReduceAction ( CreateP_RegAction  ));
						actionTable[50] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._3 , new ShiftAction ( 80  ));
						newActionList.Add(TOKENS._4 , new ShiftAction ( 81  ));
						newActionList.Add(TOKENS._5 , new ShiftAction ( 82  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 83  ));
						actionTable[51] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 53  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 54  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP1_RegularExpression  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_RegularExpression  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP1_RegularExpression  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 55  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 56  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 85  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 86  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 87  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpression  ));
						actionTable[52] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						actionTable[53] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						actionTable[54] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 88  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 89  ));
						actionTable[55] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 92  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 93  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 94  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 95  ));
						actionTable[56] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP_Goal  ));
						actionTable[57] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._2 , new ShiftAction ( 96  ));
						actionTable[58] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_CodeBlock  ));
						actionTable[59] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 65  ));
						newActionList.Add(TOKENS._2 , new ShiftAction ( 98  ));
						newActionList.Add(TOKENS._30 , new ShiftAction ( 66  ));
						newActionList.Add(TOKENS._31 , new ShiftAction ( 67  ));
						newActionList.Add(TOKENS._32 , new ShiftAction ( 68  ));
						actionTable[60] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_SettingsDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_SettingsDecls  ));
						newActionList.Add(TOKENS._30 , new ReduceAction ( CreateP1_SettingsDecls  ));
						newActionList.Add(TOKENS._31 , new ReduceAction ( CreateP1_SettingsDecls  ));
						newActionList.Add(TOKENS._32 , new ReduceAction ( CreateP1_SettingsDecls  ));
						actionTable[61] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_Setting  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_Setting  ));
						newActionList.Add(TOKENS._30 , new ReduceAction ( CreateP_Setting  ));
						newActionList.Add(TOKENS._31 , new ReduceAction ( CreateP_Setting  ));
						newActionList.Add(TOKENS._32 , new ReduceAction ( CreateP_Setting  ));
						actionTable[62] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_Setting  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_Setting  ));
						newActionList.Add(TOKENS._30 , new ReduceAction ( CreateP1_Setting  ));
						newActionList.Add(TOKENS._31 , new ReduceAction ( CreateP1_Setting  ));
						newActionList.Add(TOKENS._32 , new ReduceAction ( CreateP1_Setting  ));
						actionTable[63] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP2_Setting  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP2_Setting  ));
						newActionList.Add(TOKENS._30 , new ReduceAction ( CreateP2_Setting  ));
						newActionList.Add(TOKENS._31 , new ReduceAction ( CreateP2_Setting  ));
						newActionList.Add(TOKENS._32 , new ReduceAction ( CreateP2_Setting  ));
						actionTable[64] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 99  ));
						actionTable[65] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 101  ));
						newActionList.Add(TOKENS.Id , new ShiftAction ( 102  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 103  ));
						actionTable[66] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 101  ));
						newActionList.Add(TOKENS.Id , new ShiftAction ( 102  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 103  ));
						actionTable[67] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 101  ));
						newActionList.Add(TOKENS.Id , new ShiftAction ( 102  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 103  ));
						actionTable[68] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 72  ));
						newActionList.Add(TOKENS._2 , new ShiftAction ( 107  ));
						actionTable[69] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ErrorProductionDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_ErrorProductionDecls  ));
						actionTable[70] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Code , new ShiftAction ( 109  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_CodeBlock  ));
						actionTable[71] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._3 , new ShiftAction ( 110  ));
						actionTable[72] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_ProductionDecls  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ProductionDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_ProductionDecls  ));
						actionTable[73] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP_ProductionsSection  ));
						newActionList.Add(TOKENS._0 , new ReduceAction ( CreateP_ProductionsSection  ));
						actionTable[74] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Code , new ShiftAction ( 112  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_CodeBlock  ));
						actionTable[75] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 113  ));
						actionTable[76] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 117  ));
						actionTable[77] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorReduceAction ( Sa.OnErrProductionHead_1  ));
						newActionList.Add(TOKENS.Id , new ErrorReduceAction ( Sa.OnErrProductionHead_1  ));
						newActionList.Add(TOKENS.Code , new ErrorReduceAction ( Sa.OnErrProductionHead_1  ));
						newActionList.Add(TOKENS._2 , new ErrorReduceAction ( Sa.OnErrProductionHead_1  ));
						newActionList.Add(TOKENS._17 , new ErrorReduceAction ( Sa.OnErrProductionHead_1  ));
						actionTable[78] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 122  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 123  ));
						newActionList.Add(TOKENS._16 , new ShiftAction ( 124  ));
						actionTable[79] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 127  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 128  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 129  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 130  ));
						actionTable[80] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_RegExpDecl  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegExpDecl  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_RegExpDecl  ));
						actionTable[81] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 133  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 134  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 135  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 136  ));
						actionTable[82] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 53  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 54  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 55  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 56  ));
						actionTable[83] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 53  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 54  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 55  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 56  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 85  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 86  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 87  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						actionTable[84] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						actionTable[85] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						actionTable[86] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						actionTable[87] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						actionTable[88] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 139  ));
						actionTable[89] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._8 , new ShiftAction ( 140  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 141  ));
						actionTable[90] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 92  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 93  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 94  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 95  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP1_RegularExpression  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 143  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 144  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 145  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpression  ));
						actionTable[91] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						actionTable[92] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						actionTable[93] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 146  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 147  ));
						actionTable[94] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 92  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 93  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 94  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 95  ));
						actionTable[95] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP_HeadSection  ));
						actionTable[96] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_SettingsDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_SettingsDecls  ));
						newActionList.Add(TOKENS._30 , new ReduceAction ( CreateP_SettingsDecls  ));
						newActionList.Add(TOKENS._31 , new ReduceAction ( CreateP_SettingsDecls  ));
						newActionList.Add(TOKENS._32 , new ReduceAction ( CreateP_SettingsDecls  ));
						actionTable[97] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP_SettingsSection  ));
						newActionList.Add(TOKENS._0 , new ReduceAction ( CreateP_SettingsSection  ));
						actionTable[98] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorReduceAction ( Sa.OnErrPrecSetting_1  ));
						newActionList.Add(TOKENS._2 , new ErrorReduceAction ( Sa.OnErrPrecSetting_1  ));
						newActionList.Add(TOKENS._30 , new ErrorReduceAction ( Sa.OnErrPrecSetting_1  ));
						newActionList.Add(TOKENS._31 , new ErrorReduceAction ( Sa.OnErrPrecSetting_1  ));
						newActionList.Add(TOKENS._32 , new ErrorReduceAction ( Sa.OnErrPrecSetting_1  ));
						actionTable[99] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 149  ));
						newActionList.Add(TOKENS._18 , new ShiftAction ( 150  ));
						actionTable[100] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 151  ));
						actionTable[101] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP3_TerminalList  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP3_TerminalList  ));
						actionTable[102] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP2_TerminalList  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP2_TerminalList  ));
						actionTable[103] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 152  ));
						newActionList.Add(TOKENS._18 , new ShiftAction ( 150  ));
						actionTable[104] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 153  ));
						newActionList.Add(TOKENS._18 , new ShiftAction ( 150  ));
						actionTable[105] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ErrorProductionDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ErrorProductionDecls  ));
						actionTable[106] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._EOF , new ReduceAction ( CreateP_ErrorSection  ));
						newActionList.Add(TOKENS._0 , new ReduceAction ( CreateP_ErrorSection  ));
						actionTable[107] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ErrorProductionDecl  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ErrorProductionDecl  ));
						actionTable[108] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_CodeBlock  ));
						actionTable[109] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 158  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 159  ));
						newActionList.Add(TOKENS._14 , new ShiftAction ( 160  ));
						newActionList.Add(TOKENS._16 , new ShiftAction ( 161  ));
						actionTable[110] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 164  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP2_DependecyRelations  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP2_DependecyRelations  ));
						newActionList.Add(TOKENS._17 , new ShiftAction ( 165  ));
						actionTable[111] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_CodeBlock  ));
						actionTable[112] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorReduceAction ( Sa.OnErrProductionAttributeDecls_2  ));
						newActionList.Add(TOKENS.Id , new ErrorReduceAction ( Sa.OnErrProductionAttributeDecls_2  ));
						newActionList.Add(TOKENS.Code , new ErrorReduceAction ( Sa.OnErrProductionAttributeDecls_2  ));
						newActionList.Add(TOKENS._2 , new ErrorReduceAction ( Sa.OnErrProductionAttributeDecls_2  ));
						newActionList.Add(TOKENS._17 , new ErrorReduceAction ( Sa.OnErrProductionAttributeDecls_2  ));
						actionTable[113] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorPatternReduceAction ( Sa.OnErrProductionAttributeDecls_3  ));
						newActionList.Add(TOKENS.Id , new ErrorPatternReduceAction ( Sa.OnErrProductionAttributeDecls_3  ));
						newActionList.Add(TOKENS.Code , new ErrorPatternReduceAction ( Sa.OnErrProductionAttributeDecls_3  ));
						newActionList.Add(TOKENS._2 , new ErrorPatternReduceAction ( Sa.OnErrProductionAttributeDecls_3  ));
						newActionList.Add(TOKENS._4 , new ShiftAction ( 166  ));
						newActionList.Add(TOKENS._17 , new ErrorPatternReduceAction ( Sa.OnErrProductionAttributeDecls_3  ));
						newActionList.Add(TOKENS._18 , new ShiftAction ( 167  ));
						actionTable[114] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_AttributeDecls  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_AttributeDecls  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_AttributeDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_AttributeDecls  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_AttributeDecls  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_AttributeDecls  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP_AttributeDecls  ));
						actionTable[115] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._19 , new ShiftAction ( 168  ));
						actionTable[116] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP_NTName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 169  ));
						actionTable[117] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Code , new ShiftAction ( 171  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS._4 , new ShiftAction ( 172  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 173  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_CodeBlock  ));
						actionTable[118] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_ProductionExp  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ProductionExp  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_ProductionExp  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_ProductionExp  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_ProductionExp  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_ProductionExp  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_ProductionExp  ));
						actionTable[119] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_ProductionContent  ));
						newActionList.Add(TOKENS.Id , new ShiftAction ( 122  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 123  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_ProductionContent  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ProductionContent  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_ProductionContent  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_ProductionContent  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_ProductionContent  ));
						actionTable[120] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_ProductionTerms  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ProductionTerms  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_ProductionTerms  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_ProductionTerms  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_ProductionTerms  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_ProductionTerms  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_ProductionTerms  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_ProductionTerms  ));
						actionTable[121] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_ProductionTerm  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ProductionTerm  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_ProductionTerm  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_ProductionTerm  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ProductionTerm  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_ProductionTerm  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_ProductionTerm  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_ProductionTerm  ));
						actionTable[122] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_ProductionTerm  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ProductionTerm  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_ProductionTerm  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_ProductionTerm  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_ProductionTerm  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_ProductionTerm  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_ProductionTerm  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_ProductionTerm  ));
						actionTable[123] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_ProductionContent  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ProductionContent  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_ProductionContent  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_ProductionContent  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_ProductionContent  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_ProductionContent  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_ProductionContent  ));
						actionTable[124] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 175  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 176  ));
						actionTable[125] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 127  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 128  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_RegularExpression  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 129  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 130  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 178  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 179  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 180  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpression  ));
						actionTable[126] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						actionTable[127] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						actionTable[128] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 181  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 182  ));
						actionTable[129] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 185  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 186  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 187  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 188  ));
						actionTable[130] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 189  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 190  ));
						actionTable[131] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 133  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 134  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_RegularExpression  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 135  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 136  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 192  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 193  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 194  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpression  ));
						actionTable[132] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						actionTable[133] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						actionTable[134] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 195  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 196  ));
						actionTable[135] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 199  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 200  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 201  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 202  ));
						actionTable[136] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 53  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 54  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP_RegularExpression  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_RegularExpression  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP_RegularExpression  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 55  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 56  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 85  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 86  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 87  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpression  ));
						actionTable[137] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 203  ));
						newActionList.Add(TOKENS._8 , new ShiftAction ( 204  ));
						actionTable[138] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_StringList  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP_StringList  ));
						actionTable[139] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						actionTable[140] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 92  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 93  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 94  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 95  ));
						actionTable[141] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 92  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 93  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 94  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 95  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 143  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 144  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 145  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						actionTable[142] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						actionTable[143] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						actionTable[144] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						actionTable[145] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						actionTable[146] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 139  ));
						actionTable[147] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._8 , new ShiftAction ( 207  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 141  ));
						actionTable[148] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_PrecSetting  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_PrecSetting  ));
						newActionList.Add(TOKENS._30 , new ReduceAction ( CreateP_PrecSetting  ));
						newActionList.Add(TOKENS._31 , new ReduceAction ( CreateP_PrecSetting  ));
						newActionList.Add(TOKENS._32 , new ReduceAction ( CreateP_PrecSetting  ));
						actionTable[149] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 208  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 209  ));
						actionTable[150] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ErrorReduceAction ( Sa.OnErrTerminalList_4  ));
						newActionList.Add(TOKENS._18 , new ErrorReduceAction ( Sa.OnErrTerminalList_4  ));
						actionTable[151] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_LeftAssociationSetting  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_LeftAssociationSetting  ));
						newActionList.Add(TOKENS._30 , new ReduceAction ( CreateP_LeftAssociationSetting  ));
						newActionList.Add(TOKENS._31 , new ReduceAction ( CreateP_LeftAssociationSetting  ));
						newActionList.Add(TOKENS._32 , new ReduceAction ( CreateP_LeftAssociationSetting  ));
						actionTable[152] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_RightAssociationSetting  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_RightAssociationSetting  ));
						newActionList.Add(TOKENS._30 , new ReduceAction ( CreateP_RightAssociationSetting  ));
						newActionList.Add(TOKENS._31 , new ReduceAction ( CreateP_RightAssociationSetting  ));
						newActionList.Add(TOKENS._32 , new ReduceAction ( CreateP_RightAssociationSetting  ));
						actionTable[153] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 210  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 211  ));
						actionTable[154] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_ErrorProductionExp  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_ErrorProductionExp  ));
						actionTable[155] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 158  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 159  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_ErrorProductionContent  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_ErrorProductionContent  ));
						actionTable[156] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ErrorProductionTerms  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_ErrorProductionTerms  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_ErrorProductionTerms  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_ErrorProductionTerms  ));
						actionTable[157] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ErrorProductionTerm  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_ErrorProductionTerm  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_ErrorProductionTerm  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_ErrorProductionTerm  ));
						actionTable[158] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ErrorProductionTerm  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_ErrorProductionTerm  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_ErrorProductionTerm  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_ErrorProductionTerm  ));
						actionTable[159] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 158  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 159  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP2_ErrorProductionContent  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP2_ErrorProductionContent  ));
						actionTable[160] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP3_ErrorProductionContent  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP3_ErrorProductionContent  ));
						actionTable[161] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ShiftAction ( 164  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ProductionDecl  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ProductionDecl  ));
						newActionList.Add(TOKENS._17 , new ShiftAction ( 165  ));
						actionTable[162] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_DependecyRelations  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_DependecyRelations  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_DependecyRelations  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_DependecyRelations  ));
						actionTable[163] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ShiftAction ( 215  ));
						actionTable[164] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 117  ));
						actionTable[165] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_ProductionAttributeDecls  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ProductionAttributeDecls  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_ProductionAttributeDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ProductionAttributeDecls  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_ProductionAttributeDecls  ));
						actionTable[166] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 117  ));
						actionTable[167] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 220  ));
						actionTable[168] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Number , new ShiftAction ( 221  ));
						actionTable[169] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorPatternReduceAction ( Sa.OnErrProductionHead_2  ));
						newActionList.Add(TOKENS.Id , new ErrorPatternReduceAction ( Sa.OnErrProductionHead_2  ));
						newActionList.Add(TOKENS.Code , new ErrorPatternReduceAction ( Sa.OnErrProductionHead_2  ));
						newActionList.Add(TOKENS._2 , new ErrorPatternReduceAction ( Sa.OnErrProductionHead_2  ));
						newActionList.Add(TOKENS._17 , new ErrorPatternReduceAction ( Sa.OnErrProductionHead_2  ));
						actionTable[170] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_CodeBlock  ));
						actionTable[171] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_ProductionHead  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ProductionHead  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_ProductionHead  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ProductionHead  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_ProductionHead  ));
						actionTable[172] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 122  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 123  ));
						newActionList.Add(TOKENS._16 , new ShiftAction ( 124  ));
						actionTable[173] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_ProductionTerms  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ProductionTerms  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_ProductionTerms  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_ProductionTerms  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ProductionTerms  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_ProductionTerms  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_ProductionTerms  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_ProductionTerms  ));
						actionTable[174] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorPatternReduceAction ( Sa.OnErrRegExpDecl_3  ));
						newActionList.Add(TOKENS.Id , new ErrorPatternReduceAction ( Sa.OnErrRegExpDecl_3  ));
						newActionList.Add(TOKENS._2 , new ErrorPatternReduceAction ( Sa.OnErrRegExpDecl_3  ));
						actionTable[175] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 127  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 128  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 129  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 130  ));
						actionTable[176] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 127  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 128  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 129  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 130  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 178  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 179  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 180  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						actionTable[177] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						actionTable[178] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						actionTable[179] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						actionTable[180] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						actionTable[181] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 225  ));
						actionTable[182] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._8 , new ShiftAction ( 226  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 227  ));
						actionTable[183] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 185  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 186  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 187  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 188  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP1_RegularExpression  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 229  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 230  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 231  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpression  ));
						actionTable[184] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						actionTable[185] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						actionTable[186] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 232  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 233  ));
						actionTable[187] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 185  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 186  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 187  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 188  ));
						actionTable[188] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_RegExpDecl  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegExpDecl  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_RegExpDecl  ));
						actionTable[189] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 133  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 134  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 135  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 136  ));
						actionTable[190] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 133  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 134  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 135  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 136  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 192  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 193  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 194  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						actionTable[191] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						actionTable[192] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						actionTable[193] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						actionTable[194] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						actionTable[195] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 237  ));
						actionTable[196] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._8 , new ShiftAction ( 238  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 239  ));
						actionTable[197] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 199  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 200  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 201  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 202  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP1_RegularExpression  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 241  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 242  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 243  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpression  ));
						actionTable[198] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_RegularExpressionItem  ));
						actionTable[199] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpressionItem  ));
						actionTable[200] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 244  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 245  ));
						actionTable[201] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 199  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 200  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 201  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 202  ));
						actionTable[202] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_StringList  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP1_StringList  ));
						actionTable[203] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._3 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._5 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						actionTable[204] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 92  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 93  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 94  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 95  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP_RegularExpression  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 143  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 144  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 145  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpression  ));
						actionTable[205] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 203  ));
						newActionList.Add(TOKENS._8 , new ShiftAction ( 247  ));
						actionTable[206] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						actionTable[207] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_TerminalList  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP1_TerminalList  ));
						actionTable[208] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_TerminalList  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP_TerminalList  ));
						actionTable[209] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ErrorProductionHead  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_ErrorProductionHead  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ErrorProductionHead  ));
						actionTable[210] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 158  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 159  ));
						newActionList.Add(TOKENS._14 , new ShiftAction ( 160  ));
						newActionList.Add(TOKENS._16 , new ShiftAction ( 161  ));
						actionTable[211] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ErrorProductionTerms  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_ErrorProductionTerms  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_ErrorProductionTerms  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_ErrorProductionTerms  ));
						actionTable[212] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 158  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 159  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_ErrorProductionContent  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP1_ErrorProductionContent  ));
						actionTable[213] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_DependecyRelations  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_DependecyRelations  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_DependecyRelations  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_DependecyRelations  ));
						actionTable[214] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorReduceAction ( Sa.OnErrDependecyRelation_2  ));
						newActionList.Add(TOKENS.Id , new ErrorReduceAction ( Sa.OnErrDependecyRelation_2  ));
						newActionList.Add(TOKENS._2 , new ErrorReduceAction ( Sa.OnErrDependecyRelation_2  ));
						newActionList.Add(TOKENS._17 , new ErrorReduceAction ( Sa.OnErrDependecyRelation_2  ));
						actionTable[215] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP_AttributeInstDeclBase  ));
						actionTable[216] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._19 , new ShiftAction ( 249  ));
						actionTable[217] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._27 , new ShiftAction ( 250  ));
						actionTable[218] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_AttributeDecls  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_AttributeDecls  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_AttributeDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_AttributeDecls  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_AttributeDecls  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_AttributeDecls  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP1_AttributeDecls  ));
						actionTable[219] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_AttributeDecl  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_AttributeDecl  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_AttributeDecl  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_AttributeDecl  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_AttributeDecl  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_AttributeDecl  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP_AttributeDecl  ));
						newActionList.Add(TOKENS._20 , new ShiftAction ( 251  ));
						actionTable[220] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP1_NTName  ));
						actionTable[221] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_ProductionExp  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ProductionExp  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_ProductionExp  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ProductionExp  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_ProductionExp  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_ProductionExp  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_ProductionExp  ));
						actionTable[222] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 127  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 128  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_RegularExpression  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 129  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 130  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 178  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 179  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 180  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpression  ));
						actionTable[223] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 252  ));
						newActionList.Add(TOKENS._8 , new ShiftAction ( 253  ));
						actionTable[224] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_StringList  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP_StringList  ));
						actionTable[225] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						actionTable[226] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 185  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 186  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 187  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 188  ));
						actionTable[227] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 185  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 186  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 187  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 188  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 229  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 230  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 231  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						actionTable[228] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						actionTable[229] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						actionTable[230] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						actionTable[231] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						actionTable[232] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 225  ));
						actionTable[233] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._8 , new ShiftAction ( 256  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 227  ));
						actionTable[234] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 133  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 134  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_RegularExpression  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 135  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 136  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 192  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 193  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 194  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpression  ));
						actionTable[235] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 257  ));
						newActionList.Add(TOKENS._8 , new ShiftAction ( 258  ));
						actionTable[236] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP_StringList  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP_StringList  ));
						actionTable[237] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						actionTable[238] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 199  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 200  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 201  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 202  ));
						actionTable[239] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 199  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 200  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 201  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 202  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 241  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 242  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 243  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP7_RegularExpressionItem  ));
						actionTable[240] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP4_RegularExpressionItem  ));
						actionTable[241] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP5_RegularExpressionItem  ));
						actionTable[242] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP6_RegularExpressionItem  ));
						actionTable[243] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP2_RegularExpressionItem  ));
						actionTable[244] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 237  ));
						actionTable[245] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._8 , new ShiftAction ( 261  ));
						newActionList.Add(TOKENS._12 , new ShiftAction ( 239  ));
						actionTable[246] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						actionTable[247] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_ErrorProductionExp  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_ErrorProductionExp  ));
						actionTable[248] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 262  ));
						actionTable[249] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 117  ));
						newActionList.Add(TOKENS._4 , new ShiftAction ( 266  ));
						actionTable[250] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 270  ));
						actionTable[251] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_StringList  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP1_StringList  ));
						actionTable[252] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						actionTable[253] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 185  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 186  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 187  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 188  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP_RegularExpression  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 229  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 230  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 231  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpression  ));
						actionTable[254] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 252  ));
						newActionList.Add(TOKENS._8 , new ShiftAction ( 271  ));
						actionTable[255] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						actionTable[256] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP1_StringList  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP1_StringList  ));
						actionTable[257] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						actionTable[258] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 199  ));
						newActionList.Add(TOKENS.String , new ShiftAction ( 200  ));
						newActionList.Add(TOKENS._6 , new ShiftAction ( 201  ));
						newActionList.Add(TOKENS._7 , new ShiftAction ( 202  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP_RegularExpression  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 241  ));
						newActionList.Add(TOKENS._10 , new ShiftAction ( 242  ));
						newActionList.Add(TOKENS._11 , new ShiftAction ( 243  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP_RegularExpression  ));
						actionTable[259] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.String , new ShiftAction ( 257  ));
						newActionList.Add(TOKENS._8 , new ShiftAction ( 272  ));
						actionTable[260] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP8_RegularExpressionItem  ));
						actionTable[261] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._20 , new ShiftAction ( 273  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP_AttributeDecl  ));
						actionTable[262] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_AttributeInstDecl  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_AttributeInstDecl  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_AttributeInstDecl  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_AttributeInstDecl  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_AttributeInstDecl  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_AttributeInstDecl  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP_AttributeInstDecl  ));
						actionTable[263] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Code , new ShiftAction ( 275  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS._4 , new ShiftAction ( 276  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS._18 , new ShiftAction ( 277  ));
						actionTable[264] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_AttributeInstDecls  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_AttributeInstDecls  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_AttributeInstDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_AttributeInstDecls  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_AttributeInstDecls  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_AttributeInstDecls  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP_AttributeInstDecls  ));
						actionTable[265] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Code , new ShiftAction ( 112  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_CodeBlock  ));
						actionTable[266] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_AttributeDecl  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_AttributeDecl  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_AttributeDecl  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_AttributeDecl  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_AttributeDecl  ));
						newActionList.Add(TOKENS._9 , new ShiftAction ( 279  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_AttributeDecl  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP1_AttributeDecl  ));
						newActionList.Add(TOKENS._22 , new ShiftAction ( 280  ));
						newActionList.Add(TOKENS._24 , new ShiftAction ( 281  ));
						actionTable[267] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._19 , new ShiftAction ( 282  ));
						newActionList.Add(TOKENS._21 , new ShiftAction ( 283  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._26 , new ShiftAction ( 284  ));
						actionTable[268] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 285  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP_ClassFullName  ));
						actionTable[269] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._25 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP_TypeId  ));
						actionTable[270] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						actionTable[271] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS.String , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._6 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._7 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._8 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._10 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._11 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						newActionList.Add(TOKENS._12 , new ReduceAction ( CreateP3_RegularExpressionItem  ));
						actionTable[272] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 289  ));
						actionTable[273] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ErrorPatternReduceAction ( Sa.OnErrDependecyRelation_3  ));
						newActionList.Add(TOKENS.Id , new ErrorPatternReduceAction ( Sa.OnErrDependecyRelation_3  ));
						newActionList.Add(TOKENS._2 , new ErrorPatternReduceAction ( Sa.OnErrDependecyRelation_3  ));
						newActionList.Add(TOKENS._17 , new ErrorPatternReduceAction ( Sa.OnErrDependecyRelation_3  ));
						actionTable[274] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_CodeBlock  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_CodeBlock  ));
						actionTable[275] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS.Code , new ShiftAction ( 112  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_CodeBlock  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_CodeBlock  ));
						actionTable[276] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 117  ));
						actionTable[277] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_DependecyRelation  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_DependecyRelation  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_DependecyRelation  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_DependecyRelation  ));
						actionTable[278] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP3_AttributeType  ));
						actionTable[279] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._23 , new ShiftAction ( 292  ));
						actionTable[280] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP4_AttributeType  ));
						actionTable[281] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 270  ));
						actionTable[282] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 297  ));
						actionTable[283] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 270  ));
						actionTable[284] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 299  ));
						actionTable[285] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ShiftAction ( 300  ));
						newActionList.Add(TOKENS._22 , new ShiftAction ( 301  ));
						newActionList.Add(TOKENS._24 , new ShiftAction ( 302  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP1_AttributeDecl  ));
						actionTable[286] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._19 , new ShiftAction ( 303  ));
						newActionList.Add(TOKENS._21 , new ShiftAction ( 304  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._26 , new ShiftAction ( 305  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP1_AttributeType  ));
						actionTable[287] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 306  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP_ClassFullName  ));
						actionTable[288] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._25 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP_TypeId  ));
						actionTable[289] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_DependecyRelation  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_DependecyRelation  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_DependecyRelation  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_DependecyRelation  ));
						actionTable[290] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_AttributeInstDecls  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_AttributeInstDecls  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_AttributeInstDecls  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_AttributeInstDecls  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_AttributeInstDecls  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_AttributeInstDecls  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP1_AttributeInstDecls  ));
						actionTable[291] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP2_AttributeType  ));
						actionTable[292] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 285  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP1_ClassFullName  ));
						actionTable[293] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ShiftAction ( 307  ));
						newActionList.Add(TOKENS._17 , new ShiftAction ( 308  ));
						newActionList.Add(TOKENS._22 , new ShiftAction ( 309  ));
						newActionList.Add(TOKENS._24 , new ShiftAction ( 310  ));
						actionTable[294] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._19 , new ShiftAction ( 311  ));
						newActionList.Add(TOKENS._21 , new ShiftAction ( 312  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP1_AttributeType  ));
						newActionList.Add(TOKENS._26 , new ShiftAction ( 313  ));
						actionTable[295] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP_ClassFullName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 314  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP_ClassFullName  ));
						actionTable[296] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._25 , new ReduceAction ( CreateP_TypeId  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP_TypeId  ));
						actionTable[297] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 285  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP2_ClassFullName  ));
						actionTable[298] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._25 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP1_TypeId  ));
						actionTable[299] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP3_AttributeType  ));
						actionTable[300] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._23 , new ShiftAction ( 315  ));
						actionTable[301] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP4_AttributeType  ));
						actionTable[302] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 289  ));
						actionTable[303] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 297  ));
						actionTable[304] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 289  ));
						actionTable[305] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 319  ));
						actionTable[306] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP3_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP3_AttributeType  ));
						actionTable[307] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._ERROR , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS.Id , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS.Code , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._2 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._4 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._18 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP_AttributeType  ));
						actionTable[308] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._23 , new ShiftAction ( 320  ));
						actionTable[309] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP4_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP4_AttributeType  ));
						actionTable[310] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 297  ));
						actionTable[311] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 297  ));
						actionTable[312] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 297  ));
						actionTable[313] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS.Id , new ShiftAction ( 324  ));
						actionTable[314] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP2_AttributeType  ));
						actionTable[315] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 306  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP1_ClassFullName  ));
						actionTable[316] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ShiftAction ( 307  ));
						newActionList.Add(TOKENS._17 , new ShiftAction ( 325  ));
						newActionList.Add(TOKENS._22 , new ShiftAction ( 309  ));
						newActionList.Add(TOKENS._24 , new ShiftAction ( 310  ));
						actionTable[317] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 306  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP2_ClassFullName  ));
						actionTable[318] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._25 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP1_TypeId  ));
						actionTable[319] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP2_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP2_AttributeType  ));
						actionTable[320] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP1_ClassFullName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 314  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP1_ClassFullName  ));
						actionTable[321] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ShiftAction ( 307  ));
						newActionList.Add(TOKENS._17 , new ShiftAction ( 326  ));
						newActionList.Add(TOKENS._22 , new ShiftAction ( 309  ));
						newActionList.Add(TOKENS._24 , new ShiftAction ( 310  ));
						actionTable[322] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP2_ClassFullName  ));
						newActionList.Add(TOKENS._25 , new ShiftAction ( 314  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP2_ClassFullName  ));
						actionTable[323] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._19 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._21 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._25 , new ReduceAction ( CreateP1_TypeId  ));
						newActionList.Add(TOKENS._26 , new ReduceAction ( CreateP1_TypeId  ));
						actionTable[324] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._27 , new ReduceAction ( CreateP_AttributeType  ));
						actionTable[325] = newActionList;
						newActionList = new ActionList();
						newActionList.Add(TOKENS._9 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._17 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._22 , new ReduceAction ( CreateP_AttributeType  ));
						newActionList.Add(TOKENS._24 , new ReduceAction ( CreateP_AttributeType  ));
						actionTable[326] = newActionList;
					}
        public Action GetAction(int state, TOKENS tokenType)
        {
            int actionIndex = actionTable[state].IndexOfKey(tokenType);
            if (actionIndex != -1)
            {
                return actionTable[state].Values[actionIndex];
            }
            else
                return new ErrorAction();
        }

        public delegate void ErrorRoutine(Environment env);

        public delegate NonTerminal NonTerminalCreator();

        // Array of states
        //write state number here
		private ActionList[] actionTable = new ActionList[ 327];

		//NonTerminal Creators
				public NonTerminal  CreateP_AttributeDecl()
        {          
			return new P_AttributeDecl();           
        }
				public NonTerminal  CreateP1_AttributeDecl()
        {          
			return new P1_AttributeDecl();           
        }
				public NonTerminal  CreateP_AttributeDecls()
        {          
			return new P_AttributeDecls();           
        }
				public NonTerminal  CreateP1_AttributeDecls()
        {          
			return new P1_AttributeDecls();           
        }
				public NonTerminal  CreateP_AttributeInstDecl()
        {          
			return new P_AttributeInstDecl();           
        }
				public NonTerminal  CreateP_AttributeInstDeclBase()
        {          
			return new P_AttributeInstDeclBase();           
        }
				public NonTerminal  CreateP_AttributeInstDecls()
        {          
			return new P_AttributeInstDecls();           
        }
				public NonTerminal  CreateP1_AttributeInstDecls()
        {          
			return new P1_AttributeInstDecls();           
        }
				public NonTerminal  CreateP_AttributeType()
        {          
			return new P_AttributeType();           
        }
				public NonTerminal  CreateP1_AttributeType()
        {          
			return new P1_AttributeType();           
        }
				public NonTerminal  CreateP2_AttributeType()
        {          
			return new P2_AttributeType();           
        }
				public NonTerminal  CreateP3_AttributeType()
        {          
			return new P3_AttributeType();           
        }
				public NonTerminal  CreateP4_AttributeType()
        {          
			return new P4_AttributeType();           
        }
				public NonTerminal  CreateP_ClassFullName()
        {          
			return new P_ClassFullName();           
        }
				public NonTerminal  CreateP1_ClassFullName()
        {          
			return new P1_ClassFullName();           
        }
				public NonTerminal  CreateP2_ClassFullName()
        {          
			return new P2_ClassFullName();           
        }
				public NonTerminal  CreateP_CodeBlock()
        {          
			return new P_CodeBlock();           
        }
				public NonTerminal  CreateP1_CodeBlock()
        {          
			return new P1_CodeBlock();           
        }
				public NonTerminal  CreateP_DependecyRelation()
        {          
			return new P_DependecyRelation();           
        }
				public NonTerminal  CreateP1_DependecyRelation()
        {          
			return new P1_DependecyRelation();           
        }
				public NonTerminal  CreateP_DependecyRelations()
        {          
			return new P_DependecyRelations();           
        }
				public NonTerminal  CreateP1_DependecyRelations()
        {          
			return new P1_DependecyRelations();           
        }
				public NonTerminal  CreateP2_DependecyRelations()
        {          
			return new P2_DependecyRelations();           
        }
				public NonTerminal  CreateP_ErrorProductionContent()
        {          
			return new P_ErrorProductionContent();           
        }
				public NonTerminal  CreateP1_ErrorProductionContent()
        {          
			return new P1_ErrorProductionContent();           
        }
				public NonTerminal  CreateP2_ErrorProductionContent()
        {          
			return new P2_ErrorProductionContent();           
        }
				public NonTerminal  CreateP3_ErrorProductionContent()
        {          
			return new P3_ErrorProductionContent();           
        }
				public NonTerminal  CreateP_ErrorProductionDecl()
        {          
			return new P_ErrorProductionDecl();           
        }
				public NonTerminal  CreateP_ErrorProductionDecls()
        {          
			return new P_ErrorProductionDecls();           
        }
				public NonTerminal  CreateP1_ErrorProductionDecls()
        {          
			return new P1_ErrorProductionDecls();           
        }
				public NonTerminal  CreateP_ErrorProductionExp()
        {          
			return new P_ErrorProductionExp();           
        }
				public NonTerminal  CreateP1_ErrorProductionExp()
        {          
			return new P1_ErrorProductionExp();           
        }
				public NonTerminal  CreateP_ErrorProductionHead()
        {          
			return new P_ErrorProductionHead();           
        }
				public NonTerminal  CreateP_ErrorProductionTerm()
        {          
			return new P_ErrorProductionTerm();           
        }
				public NonTerminal  CreateP1_ErrorProductionTerm()
        {          
			return new P1_ErrorProductionTerm();           
        }
				public NonTerminal  CreateP_ErrorProductionTerms()
        {          
			return new P_ErrorProductionTerms();           
        }
				public NonTerminal  CreateP1_ErrorProductionTerms()
        {          
			return new P1_ErrorProductionTerms();           
        }
				public NonTerminal  CreateP_ErrorSection()
        {          
			return new P_ErrorSection();           
        }
				public NonTerminal  CreateP_Goal()
        {          
			return new P_Goal();           
        }
				public NonTerminal  CreateP1_Goal()
        {          
			return new P1_Goal();           
        }
				public NonTerminal  CreateP2_Goal()
        {          
			return new P2_Goal();           
        }
				public NonTerminal  CreateP3_Goal()
        {          
			return new P3_Goal();           
        }
				public NonTerminal  CreateP4_Goal()
        {          
			return new P4_Goal();           
        }
				public NonTerminal  CreateP5_Goal()
        {          
			return new P5_Goal();           
        }
				public NonTerminal  CreateP6_Goal()
        {          
			return new P6_Goal();           
        }
				public NonTerminal  CreateP7_Goal()
        {          
			return new P7_Goal();           
        }
				public NonTerminal  CreateP_HeadSection()
        {          
			return new P_HeadSection();           
        }
				public NonTerminal  CreateP_LeftAssociationSetting()
        {          
			return new P_LeftAssociationSetting();           
        }
				public NonTerminal  CreateP_NTName()
        {          
			return new P_NTName();           
        }
				public NonTerminal  CreateP1_NTName()
        {          
			return new P1_NTName();           
        }
				public NonTerminal  CreateP_PrecSetting()
        {          
			return new P_PrecSetting();           
        }
				public NonTerminal  CreateP_ProductionAttributeDecls()
        {          
			return new P_ProductionAttributeDecls();           
        }
				public NonTerminal  CreateP1_ProductionAttributeDecls()
        {          
			return new P1_ProductionAttributeDecls();           
        }
				public NonTerminal  CreateP_ProductionContent()
        {          
			return new P_ProductionContent();           
        }
				public NonTerminal  CreateP1_ProductionContent()
        {          
			return new P1_ProductionContent();           
        }
				public NonTerminal  CreateP_ProductionDecl()
        {          
			return new P_ProductionDecl();           
        }
				public NonTerminal  CreateP_ProductionDecls()
        {          
			return new P_ProductionDecls();           
        }
				public NonTerminal  CreateP1_ProductionDecls()
        {          
			return new P1_ProductionDecls();           
        }
				public NonTerminal  CreateP_ProductionExp()
        {          
			return new P_ProductionExp();           
        }
				public NonTerminal  CreateP1_ProductionExp()
        {          
			return new P1_ProductionExp();           
        }
				public NonTerminal  CreateP_ProductionHead()
        {          
			return new P_ProductionHead();           
        }
				public NonTerminal  CreateP_ProductionsSection()
        {          
			return new P_ProductionsSection();           
        }
				public NonTerminal  CreateP1_ProductionsSection()
        {          
			return new P1_ProductionsSection();           
        }
				public NonTerminal  CreateP_ProductionTerm()
        {          
			return new P_ProductionTerm();           
        }
				public NonTerminal  CreateP1_ProductionTerm()
        {          
			return new P1_ProductionTerm();           
        }
				public NonTerminal  CreateP_ProductionTerms()
        {          
			return new P_ProductionTerms();           
        }
				public NonTerminal  CreateP1_ProductionTerms()
        {          
			return new P1_ProductionTerms();           
        }
				public NonTerminal  CreateP_RegAction()
        {          
			return new P_RegAction();           
        }
				public NonTerminal  CreateP1_RegAction()
        {          
			return new P1_RegAction();           
        }
				public NonTerminal  CreateP_RegActions()
        {          
			return new P_RegActions();           
        }
				public NonTerminal  CreateP1_RegActions()
        {          
			return new P1_RegActions();           
        }
				public NonTerminal  CreateP_RegExpActionsSection()
        {          
			return new P_RegExpActionsSection();           
        }
				public NonTerminal  CreateP_RegExpDecl()
        {          
			return new P_RegExpDecl();           
        }
				public NonTerminal  CreateP1_RegExpDecl()
        {          
			return new P1_RegExpDecl();           
        }
				public NonTerminal  CreateP_RegExpDecls()
        {          
			return new P_RegExpDecls();           
        }
				public NonTerminal  CreateP1_RegExpDecls()
        {          
			return new P1_RegExpDecls();           
        }
				public NonTerminal  CreateP_RegExpDeclsSection()
        {          
			return new P_RegExpDeclsSection();           
        }
				public NonTerminal  CreateP_RegularExpression()
        {          
			return new P_RegularExpression();           
        }
				public NonTerminal  CreateP1_RegularExpression()
        {          
			return new P1_RegularExpression();           
        }
				public NonTerminal  CreateP_RegularExpressionItem()
        {          
			return new P_RegularExpressionItem();           
        }
				public NonTerminal  CreateP1_RegularExpressionItem()
        {          
			return new P1_RegularExpressionItem();           
        }
				public NonTerminal  CreateP2_RegularExpressionItem()
        {          
			return new P2_RegularExpressionItem();           
        }
				public NonTerminal  CreateP3_RegularExpressionItem()
        {          
			return new P3_RegularExpressionItem();           
        }
				public NonTerminal  CreateP4_RegularExpressionItem()
        {          
			return new P4_RegularExpressionItem();           
        }
				public NonTerminal  CreateP5_RegularExpressionItem()
        {          
			return new P5_RegularExpressionItem();           
        }
				public NonTerminal  CreateP6_RegularExpressionItem()
        {          
			return new P6_RegularExpressionItem();           
        }
				public NonTerminal  CreateP7_RegularExpressionItem()
        {          
			return new P7_RegularExpressionItem();           
        }
				public NonTerminal  CreateP8_RegularExpressionItem()
        {          
			return new P8_RegularExpressionItem();           
        }
				public NonTerminal  CreateP_RightAssociationSetting()
        {          
			return new P_RightAssociationSetting();           
        }
				public NonTerminal  CreateP_Setting()
        {          
			return new P_Setting();           
        }
				public NonTerminal  CreateP1_Setting()
        {          
			return new P1_Setting();           
        }
				public NonTerminal  CreateP2_Setting()
        {          
			return new P2_Setting();           
        }
				public NonTerminal  CreateP_SettingsDecls()
        {          
			return new P_SettingsDecls();           
        }
				public NonTerminal  CreateP1_SettingsDecls()
        {          
			return new P1_SettingsDecls();           
        }
				public NonTerminal  CreateP_SettingsSection()
        {          
			return new P_SettingsSection();           
        }
				public NonTerminal  CreateP_StringList()
        {          
			return new P_StringList();           
        }
				public NonTerminal  CreateP1_StringList()
        {          
			return new P1_StringList();           
        }
				public NonTerminal  CreateP_TerminalList()
        {          
			return new P_TerminalList();           
        }
				public NonTerminal  CreateP1_TerminalList()
        {          
			return new P1_TerminalList();           
        }
				public NonTerminal  CreateP2_TerminalList()
        {          
			return new P2_TerminalList();           
        }
				public NonTerminal  CreateP3_TerminalList()
        {          
			return new P3_TerminalList();           
        }
				public NonTerminal  CreateP_TypeId()
        {          
			return new P_TypeId();           
        }
				public NonTerminal  CreateP1_TypeId()
        {          
			return new P1_TypeId();           
        }
		

	}
    enum ACTION_TYPE
    {
        Shift, Reduce, Accept, Error, ErrorReduce, ErrorPatternReduce
    };
    abstract class Action
    {
        public abstract ACTION_TYPE ActionType
        {
            get;
        }
    }
    class ShiftAction : Action
    {
        public ShiftAction(int sstate)
        {
            ShiftState = sstate;
        }
        public override ACTION_TYPE ActionType
        {
            get
            {
                return ACTION_TYPE.Shift;
            }
        }

        public int ShiftState;
    }
    class ReduceAction : Action
    {
        public ReduceAction(ActionTable.NonTerminalCreator ntc)
        {
            CreateNonTerminal = ntc;
        }
        public override ACTION_TYPE ActionType
        {
            get
            {
                return ACTION_TYPE.Reduce;
            }
        }

        public ActionTable.NonTerminalCreator CreateNonTerminal;
    }
    class AcceptAction : Action
    {
        public override ACTION_TYPE ActionType
        {
            get { return ACTION_TYPE.Accept; }
        }
    }

    class ErrorAction : Action
    {
        public override ACTION_TYPE ActionType
        {
            get { return ACTION_TYPE.Error; }
        }
    }

    class ErrorReduceAction : Action
    {
        public ErrorReduceAction(ErrorRoutine errRoutine)
        {
            ErrRoutine = errRoutine;
        }
        public override ACTION_TYPE ActionType
        {
            get { return ACTION_TYPE.ErrorReduce; }
        }


        public ErrorRoutine ErrRoutine;
    }

    class ErrorPatternReduceAction : Action
    {
        public ErrorPatternReduceAction(ErrorRoutine errRoutine)
        {
            ErrRoutine = errRoutine;
        }

        public override ACTION_TYPE ActionType
        {
            get
            {
                return ACTION_TYPE.ErrorPatternReduce;
            }
        }
        public ErrorRoutine ErrRoutine;
    }
}
