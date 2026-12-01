using ParserGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace pGen.CodeGenerator.Csharp
{
	public partial class Production
	{
		public Production(OutputLanguage outputLanguage)
		{
			Language = outputLanguage;
			onParseRecursiveOps = new List<RecursiveEvalOp>();
			onParseVarsToNull = new List<string>();
		}
		public OutputLanguage Language;
		public Parser.Environment env { set; get; }

		public string productionName { set; get; }
		public string baseNTType { set; get; }
		public string baseNTName { set; get; }

		public string assocCode { set; get; }

		public List<RecursiveEvalOp> onParseRecursiveOps { set; get; }

		public List<string> onParseVarsToNull { set; get; }


		public void AddProductionElement(string typeName, string varName,bool isTerminal)
		{
			productionElements.Add(new ProductionElementData
			{
				typeName = typeName,
				varName = varName,
				isTerminal = isTerminal
			});
		}

		public struct ProductionElementData
		{
			public string typeName;
			public string varName;
			public bool isTerminal;
		}

		private List<ProductionElementData> productionElements = new List<ProductionElementData>();

		public List<VertexAssignment> thisNTVertexAsssignments = new List<VertexAssignment>();
		public List<VertexAssignment> otherNTVertexAsssignments = new List<VertexAssignment>();

		public List<string> addedVertices = new List<string>();

		private List<edge> addedEdges = new List<edge>();

		public void AddRuntimeEvalFunction(string Name, string AssocCode, bool Override, string BaseNTType, string BaseNTName)
		{
			runtimeEvalFunctions.Add(new RuntimeEvalFunction
			{
				name = Name,
				assocCode = AssocCode,
				isOverride = Override,
				baseNTType = BaseNTType,
				baseNTName = BaseNTName
			});
		}

		public void AddRecursiveEvalFunction(int Index, string BaseNTType, string BaseNTName, List<RecursiveEvalOp> evalOps,
			List<string> VarsToNull)
		{
			recursiveEvalFunctions.Add(
				new RecursiveEvaluateFunction
				{
					index = Index,
					baseNTType = BaseNTType,
					baseNTName = BaseNTName,
					operations = evalOps,
					varsToNull = VarsToNull
				});
		}

		public void AddOnParsePopLine(string Type, string VarName, bool WriteType, bool isTerminal)
		{
			onParsePopLines.Add(new PopLine
			{
				type = Type,
				varName = VarName,
				writeType = WriteType,
				isTerminal = isTerminal
			});
		}

		public void AddOnParseEdge(string sobjName, string svert, string dobjName, string dvert)
		{
			addedEdges.Add(new edge
			{
				sourceObj = sobjName,
				sourceVert = svert,
				dstObj = dobjName,
				dstVert = dvert
			});
		}

		public bool FormRuntimeEvaluator { set; get; }

		public int OnParsePopNum { set; get; }

		List<RuntimeEvalFunction> runtimeEvalFunctions = new List<RuntimeEvalFunction>();
		List<RecursiveEvaluateFunction> recursiveEvalFunctions = new List<RecursiveEvaluateFunction>();

		List<PopLine> onParsePopLines = new List<PopLine>();

	}

	struct RuntimeEvalFunction
	{
		public string name;
		public string assocCode;
		public bool isOverride;
		public string baseNTType;
		public string baseNTName;
	}

	struct RecursiveEvaluateFunction
	{
		public int index;
		public string baseNTType;
		public string baseNTName;
		public List<string> varsToNull;
		public List<RecursiveEvalOp> operations;
	}
	public struct RecursiveEvalOp
	{
		public bool isEvalFunction;
		//normal code
		public string assocCode;
		//recursive function call
		public string evalObjectName;
		public int evalFuncIndex;
	}

	struct PopLine
	{
		public bool writeType;
		public string type;
		public string varName;
		public bool isTerminal;

		public string cppPopTypeName()
			=> isTerminal ? type : type + "<Environment>";
	}

	public struct VertexAssignment
	{
		public string objectName;
		public string attributeName;
		public string attributeValue;
	}

	struct edge
	{
		public string sourceObj;
		public string sourceVert;
		public string dstObj;
		public string dstVert;

	}
}
