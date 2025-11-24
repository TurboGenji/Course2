#include "FST.h"

using namespace std;

AUTO::RELATION::RELATION(char* c, short ns) {
	int howmuch = 0;
	for (; c[howmuch++] != '\0';);
	this->part = new char[howmuch];
	for (int i = 0; c[i] != '\0'; i++) 
	{
		this->part[i] = c[i];
		this->part[i + 1] = c[i + 1];
	}
	this->nnode = ns;
}
AUTO::RELATION::RELATION() {
	this->part = nullptr;
	this->nnode = NULL;
}

AUTO::NODE::NODE() {
	this->n_relation = 0;
	this->relations = nullptr;
}
AUTO::NODE::NODE(short n, RELATION rel, ...) {
	this->relations = new RELATION[this->n_relation = n];
	RELATION* temp = &rel;
	for (int i = 0; i < this->n_relation; i++, temp += 3)
		this->relations[i] = *temp;
}

AUTO::FST::FST(char* s, short ns, NODE n, ...) {
	this->string = s;
	this->position = 0;
	for (this->max = 0; this->string[max] != '\0'; max++);
	NODE* temp = &n;
	this->nodes = new NODE[this->nstates = ns];
	for (int i = 0; i < this->nstates; i++, temp += 3)
		this->nodes[i] = *temp;
}

bool AUTO::RELATION::isEmpty() {
	if (this->part == nullptr) return true;
	return false;
}

static bool equel(AUTO::FST& fst, AUTO::RELATION& rel) {
	bool check = true;
	for (int i = 0; rel.part[i] != '\0' && check; i++)
	{
		if (fst.string[fst.position + i] == '\0') return false;
		check = rel.part[i] == fst.string[fst.position + i];
	}
	return check;
}

bool AUTO::check(AUTO::FST fst, AUTO::RELATION& rel) {
	bool ch = false;
	fst.position += strlen(rel.part);
	for (int i = 0; i < fst.nodes[rel.nnode].n_relation && !ch; i++)
		ch = equel(fst, fst.nodes[rel.nnode].relations[i]);
	return ch;
}

void skipChecked(AUTO::FST& fst, AUTO::RELATION rel) {
	for (int j = 0; rel.part[j] != '\0' && fst.string[fst.position] != '\0'; j++) fst.position++;
}

struct steps {
	int string_position;
	AUTO::RELATION* step;
};

struct stack {
private:
	steps arr[32];
	int position = 1;
public:
	stack() {
		arr[0] = {0, nullptr};
	}
	void push(AUTO::FST& fst, AUTO::RELATION* i) {
		arr[position].step = i;
		arr[position].string_position = fst.position;
		position++;
	}
	int pop() {
		if (position == 1) return arr[position--].step->nnode;
		return arr[--position].step->nnode;
	}
	bool isEmpty() {
		return position == 0;
	}
	AUTO::RELATION top() {
		if (position == 1) return *arr[position].step;
		return *arr[position - 1].step;
	}
	int whereWas() {
		return arr[position - 1].string_position;
	}
	bool NotSameHigher(AUTO::RELATION yes, bool backed) {
		if (backed) return !(arr[position].step->nnode == yes.nnode);
		return true;
	}
};

bool AUTO::execute(AUTO::FST& fst) {
	int where = 0;
	stack temp;
	bool backed = false;
	while (where != fst.nstates) {
		if (fst.string[fst.position] == '\0') return false;
		bool once = false;
		for (int i = 0; i < fst.nodes[where].n_relation; i++)
		{
			if (equel(fst, fst.nodes[where].relations[i]) &&
				temp.NotSameHigher(fst.nodes[where].relations[i], backed))
			{
				once = true;
				temp.push(fst, &fst.nodes[where].relations[i]);
			}
		}
		if (!once)
		{
			backed = true;
			fst.position = temp.whereWas();
			where = temp.pop();
			if (temp.isEmpty()) return false;
		}
		else
		{
			backed = false;
			skipChecked(fst, temp.top());
		}
		where = temp.top().nnode;
	}
	return true;
}

void AUTO::FST::sout() {
	for (int i = 0; this->string[i] != '\0'; i++) cout << this->string[i];
}