#pragma once
#include "Execute.h"
AUTO::FST lets(4,
	AUTO::NODE(1,
		AUTO::RELATION('l', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('t', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('s', 4))
);

AUTO::FST sidestory(9,
	AUTO::NODE(1,
		AUTO::RELATION('s', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('i', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('d', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 4)),
	AUTO::NODE(1,
		AUTO::RELATION('s', 5)),
	AUTO::NODE(1,
		AUTO::RELATION('t', 6)),
	AUTO::NODE(1,
		AUTO::RELATION('o', 7)),
	AUTO::NODE(1,
		AUTO::RELATION('r', 8)),
	AUTO::NODE(1,
		AUTO::RELATION('y', 9))
);

AUTO::FST ret(6,
	AUTO::NODE(1,
		AUTO::RELATION('r', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('t', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('u', 4)),
	AUTO::NODE(1,
		AUTO::RELATION('r', 5)),
	AUTO::NODE(1,
		AUTO::RELATION('n', 6))
);

AUTO::FST print(5,
	AUTO::NODE(1,
		AUTO::RELATION('t', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('l', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('l', 4)),
	AUTO::NODE(1,
		AUTO::RELATION(':', 5))
);

AUTO::FST read(6,
	AUTO::NODE(1,
		AUTO::RELATION('l', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('i', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('s', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('t', 4)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 5)),
	AUTO::NODE(1,
		AUTO::RELATION('n', 6))
);

AUTO::FST give(1,
	AUTO::NODE(1,
		AUTO::RELATION('=', 1))
);

AUTO::FST Equal(2,
	AUTO::NODE(1,
		AUTO::RELATION('=', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('=', 2)));
AUTO::FST more(1,
	AUTO::NODE(1,
		AUTO::RELATION('>', 1))
);
AUTO::FST Moreqaul(2,
	AUTO::NODE(1,
		AUTO::RELATION('>', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('=', 2)));
AUTO::FST Less(
	1,
	AUTO::NODE(1,
		AUTO::RELATION('<', 1))
);
AUTO::FST lessequal(2,
	AUTO::NODE(1,
		AUTO::RELATION('<', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('=', 2))
);
AUTO::FST mainstory(
	9,
	AUTO::NODE(1,
		AUTO::RELATION('m', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('a', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('i', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('n', 4)),
	AUTO::NODE(1,
		AUTO::RELATION('s', 5)),
	AUTO::NODE(1,
		AUTO::RELATION('t', 6)),
	AUTO::NODE(1,
		AUTO::RELATION('o', 7)),
	AUTO::NODE(1,
		AUTO::RELATION('r', 8)),
	AUTO::NODE(1,
		AUTO::RELATION('y', 9))
);
AUTO::FST Plus(1,
	AUTO::NODE(1,
		AUTO::RELATION('+', 1)));
AUTO::FST Minus(1,
	AUTO::NODE(1,
		AUTO::RELATION('-', 1)));
AUTO::FST divide(1,
	AUTO::NODE(1,
		AUTO::RELATION('/', 1)));
AUTO::FST multiply(
	1,
	AUTO::NODE(1,
		AUTO::RELATION('*', 1))
);
AUTO::FST Remdivide(1,
	AUTO::NODE(1,
		AUTO::RELATION('%', 1)));
AUTO::FST notequal(2,
	AUTO::NODE(1,
		AUTO::RELATION('!', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('=', 2)));
AUTO::FST str(6,
	AUTO::NODE(1,
		AUTO::RELATION('s', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('t', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('r', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('i', 4)),
	AUTO::NODE(1,
		AUTO::RELATION('n', 5)),
	AUTO::NODE(1,
		AUTO::RELATION('g', 6))
);
AUTO::FST number(6,
	AUTO::NODE(1,
		AUTO::RELATION('n', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('u', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('m', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('b', 4)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 5)),
	AUTO::NODE(1,
		AUTO::RELATION('r', 6))
);
AUTO::FST boolean(7,
	AUTO::NODE(1,
		AUTO::RELATION('b', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('o', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('o', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('l', 4)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 5)),
	AUTO::NODE(1,
		AUTO::RELATION('a', 6)),
	AUTO::NODE(1,
		AUTO::RELATION('n', 7))
);
AUTO::FST rune(4,
	AUTO::NODE(1,
		AUTO::RELATION('r', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('u', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('n', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 4))
);
AUTO::FST homebrew(8,
	AUTO::NODE(1,
		AUTO::RELATION('h', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('o', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('m', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 4)),
	AUTO::NODE(1,
		AUTO::RELATION('b', 5)),
	AUTO::NODE(1,
		AUTO::RELATION('r', 6)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 7)),
	AUTO::NODE(1,
		AUTO::RELATION('w', 8))
);
AUTO::FST lefthesis(1,
	AUTO::NODE(1,
		AUTO::RELATION('(', 1)));
AUTO::FST righthesis(1,
	AUTO::NODE(1,
		AUTO::RELATION(')', 1)));
AUTO::FST leftbrace(1,
	AUTO::NODE(1,
		AUTO::RELATION('{', 1)));
AUTO::FST rghtbrace(1,
	AUTO::NODE(1,
		AUTO::RELATION('}', 1)));
AUTO::FST repeat(6,
	AUTO::NODE(1,
		AUTO::RELATION('r', 1)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 2)),
	AUTO::NODE(1,
		AUTO::RELATION('p', 3)),
	AUTO::NODE(1,
		AUTO::RELATION('e', 4)),
	AUTO::NODE(1,
		AUTO::RELATION('a', 5)),
	AUTO::NODE(1,
		AUTO::RELATION('t', 6))
);
AUTO::FST comma(1,
	AUTO::NODE(1,
		AUTO::RELATION(',', 1)));
AUTO::FST semicolon(1,
	AUTO::NODE(1,
		AUTO::RELATION(';', 1)));
AUTO::FST rightbrace(1,
	AUTO::NODE(1,
		AUTO::RELATION('}', 1)));