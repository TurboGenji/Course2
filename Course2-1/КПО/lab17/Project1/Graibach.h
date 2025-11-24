#pragma once
#include "Error.h"
#include "LT.h"
#include <stack>
#define GRB_ERROR_SERIES 500
typedef short GRBALPHPABET;
namespace GRB {
	struct Rule {
		GRBALPHPABET nn;
		int iderror;
		short size;
		struct Chain {
			short size;
			GRBALPHPABET* nt;
			Chain() {
				size = 0;
				nt = 0;
			}
			Chain(short psize, GRBALPHPABET s ...);
			char* GetCChain(char* b);
			static GRBALPHPABET T(char t) { return GRBALPHPABET(t); }
			static GRBALPHPABET N(char n) { return -GRBALPHPABET(n); }
			static bool isT(GRBALPHPABET s) { return s > 0; }
			static bool isN(GRBALPHPABET s) { return !isT(s); }
			static char alphabet_to_char(GRBALPHPABET s) { return isT(s) ? char(s) : char(-s); }

		}*chains;
		Rule() { nn = 0x00; size = 0; }
		Rule(GRBALPHPABET pnn, int iderror, short psize, Chain c ...);
		char* getCRule(char* b, short nchain);
		short getNextChain(GRBALPHPABET t, Chain& pchain, short j);
	};
	struct Greibach {
		short size;
		GRBALPHPABET startN;
		GRBALPHPABET stbottomT;
		Rule* rules;
		Greibach() { short size = 0; startN = 0; stbottomT = 0; rules = 0; }
		Greibach(
			GRBALPHPABET pstrartN,
			GRBALPHPABET pstbottomT,
			short psize,
			Rule r ...);
		short getRule(GRBALPHPABET pnn, Rule& prule);
		Rule getRule(short n);
	};
#define NS(n) Rule::Chain::N(n)
#define TS(n) Rule::Chain::T(n)
	
}

#define MFST_DIAGN_NUMBER 3
typedef std::stack<short> MFSTSTACK;
namespace MFST {
	struct mfstState {
		short lenta_position;
		short nrulechain;
		short nrule;
		MFSTSTACK st;
		mfstState();
		mfstState(
			short pposition,
			MFSTSTACK pst,
			short pnrulechain,
			short nrule
		);
	};
	struct MFST {
		enum RC_STEP {
			NS_OK,
			NS_NORULE,
			NS_NORULECHAIN,
			NS_ERROR,
			TS_OK,
			TS_NOK,
			LENTA_END,
			SURPRISE
		};
		struct mfstDiagnosis {
			short lenta_position;
			RC_STEP rc_step;
			short nrule;
			short nrule_chain;
			mfstDiagnosis();
			mfstDiagnosis(
				short plenta_position,
				RC_STEP rc_step,
				short pnrule,
				short pnrule_chain
			);

		} diagnosis[MFST_DIAGN_NUMBER];
		short max_position;
		GRBALPHPABET* lenta;
		short lenta_position;
		short nrule;
		short nrulechain;
		short lenta_size;
		GRB::Greibach grebach;
		LT::LexTable lex;
		MFSTSTACK st;
		std::stack<mfstState> storestate;
		MFST();
		MFST(
			LT::LexTable plex,
			GRB::Greibach pgrebach
		);
		char* getCSt(char* buf);
		char* getCLenta(char* buf, short pos, short n = 25);
		char* getDiagnosis(short n, char* buf);
		bool savestate();
		bool reststate();
		bool push_chain(
			GRB::Rule::Chain chain
		);
		RC_STEP step();
		bool start();
		bool saveddiagnosis(
			RC_STEP pprc_step
		);
	};
}