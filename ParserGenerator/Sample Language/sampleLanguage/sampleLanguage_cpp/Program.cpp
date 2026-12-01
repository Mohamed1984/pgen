import Parser;
import SampleLang;

import std;
import text_conversion;

using namespace std;
using namespace Parser;
using namespace text_conversion;

int main(int argc, char* argv[])
{

	ifstream file{ "J:\\Google Drive\\Software projects\\ParserGenerator\\ParserGenerator_v7\\Sample Language\\testFile.txt" ,std::ios_base::binary};
	SampleLang::Env env;
	try
	{
		auto readerRng = std::ranges::subrange(
			std::istreambuf_iterator{ file.rdbuf() },
			std::istreambuf_iterator<char>{}
		);

		auto code = readerRng | std::ranges::to<std::string>();

		text_reader enc{ code };

		u32string codeText = enc | std::ranges::to<std::u32string>();

		class Parser<decltype(codeText),SampleLang::Env> p;

		p.Parse(codeText,env);
		env.emitter.Halt();
		auto& insts = env.emitter.GetInstructions();
		CodeEvaluator ev{ insts, env.symTable };
		ev.Evaluate();
	}
	catch (const ErrorException& e)
	{
		cout << e.what();
		ErrorReporter& errs = env.ErrReporter;
		auto& errors = errs.GetErrorList();
		for (int i = 0; i < errors.size(); i++)
			std::println("{0}",errors[i]);
	}
	catch (const exception& e)
	{
		cout << e.what() << endl;
		ErrorReporter errs = env.ErrReporter;
		auto& errors = errs.GetErrorList();
		for (int i = 0; i < errors.size(); i++)
			std::println("{0}",errors[i]);
	}
	catch (...)
	{
		std::println("Unknown error");
	}

	int cc = 1;
	return 0;
}

