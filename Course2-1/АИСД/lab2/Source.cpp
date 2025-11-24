#include <iostream>

using namespace std;

#define methodOfKeeping 2

class graph {
public:
	short id;
#if methodOfKeeping == 1
	graph* others[3];
	graph() {
		id = -1;
		for (int i = 0; i < 3; i++) others[i] = nullptr;
	}
	graph(short i) {
		id = i;	
		for (int i = 0; i < 3; i++) others[i] = nullptr;
	}
	void connectTo(graph* start = nullptr, graph* second = nullptr, graph* third = nullptr) {
		others[0] = start;
		others[1] = second;
		others[2] = third;
	}
#endif
#if methodOfKeeping == 2
	int crossings[3];
	graph(short id, int first = 0, int second = 0, int third = 0) {
		this->id = id;
		crossings[0] = first;
		crossings[1] = second;
		crossings[2] = third;
	}
#endif
#if methodOfKeeping == 3
	graph(int id) {
		this->id = id;
	}
#endif
};

struct queue {
	graph* arr[10];
	int position = 0;
	queue() {
		for (int i = 0; i < 10; i++) arr[i] = nullptr;
	}
	void insert(graph* T) {
		if (position > 9) return;
		arr[position] = T;
		position++;
		return;
	}
	void remove() {
		for (int i = 0; i < position - 1; i++) {
			arr[i] = arr[i + 1];
			arr[i + 1] = nullptr;
		}
		if (position == 1) arr[0] = nullptr;
		position--;
	}
};

struct stack {
	graph* arr[10];
	int high = 0;
	stack() {
		for (int i = 0; i < 10; i++) arr[i] = nullptr;
	}
	void insert(graph* T) {
		if (high > 9) return;
		arr[high] = T;
		high++;
		return;
	}
	graph* remove() {
		graph* temp;
		this->high == 0 ? temp = arr[0] : temp = arr[high - 1];
		arr[high] = nullptr;
		high--;
		if (high < 0) high = 0;
		return temp;
	}
	int High() {
		int i = 0;
		for (; arr[i] != nullptr; i++);
		return i;
	}
};
#if methodOfKeeping == 1
void BFS(graph begin) {
	graph* howToGo[10];
	graph* checked[10];
	int howToGoCount = 0;
	int checkNum = 0;
	queue remem;
	remem.insert(&begin);
	while (true) {
		for (int i = 0; remem.arr[0]->others[i] != nullptr && i < 3; i++)
		{
			bool check = false;
			for (int d = 0; d < checkNum && !check; d++) 
				check = checked[d]->id == remem.arr[0]->others[i]->id;
			for (int d = 0; d < remem.position && !check; d++)
				check = remem.arr[d]->id == remem.arr[0]->others[i]->id;
			if (!check) remem.insert(remem.arr[0]->others[i]);
		}
		checked[checkNum++] = remem.arr[0];
		howToGo[howToGoCount++] = remem.arr[0];
		remem.remove();
		if (howToGoCount == 10) break;
	}
	cout << "Обход в ширину:\n";
	for (int i = 0; i < 10; i++) {
		cout << howToGo[i]->id << ' ';
	}
	cout << endl;
}

void DFS(graph begin) {
	graph* howToGo[10];
	graph* checked[10];
	int howToGoCount = 0;
	int checkNum = 0;
	stack remem;
	graph* where = &begin;
	while (true) {
		for (int i = 0; where->others[i] != nullptr && i < 3; i++)
		{
			bool check = false;
			for (int d = 0; d < checkNum && !check; d++)
				check = checked[d]->id == where->others[i]->id;
			for (int d = 0; d < remem.high && !check; d++)
				check = remem.arr[d]->id == where->others[i]->id;
			if (!check) remem.insert(where->others[i]);
		}
		checked[checkNum++] = where;
		howToGo[howToGoCount++] = where;
		where = remem.remove();
		if (howToGoCount == 10) break;
	}
	cout << "Обход в длину:\n";
	for (int i = 0; i < 10; i++) {
		cout << howToGo[i]->id << ' ';
	}
	cout << endl;
	return;
}
#endif

#if methodOfKeeping == 2
graph A(1, 2, 5), B(2, 1, 7, 8), C(3, 8), D(4, 6, 9), E(5, 1, 6),
F(6, 4, 5, 9), G(7, 2, 8), H(8, 2, 3, 7), I(9, 4, 5, 10), J(10, 9);

graph* matrixOfCrossing[10][10] = { \
 {0,&B,0,0,&E,0,0,0,0,0},\
 {&A,0,0,0,0,0,&G,&H,0,0},\
 {0,0,0,0,0,0,0,&H,0,0},\
 {0,0,0,0,0,&F,0,0,&I,0},\
 {&A,0,0,0,0,&F,0,0,0,0},\
 {0,0,0,&D,&E,0,0,0,&I,0},\
 {0,&B,0,0,0,0,0,&H,0,0},\
 {0,&B,&C,0,0,0,&G,0,0,0},\
 {0,0,0,&D,&F,0,0,0,0,&J},\
 {0,0,0,0,0,0,0,0,&I,0}\
};


void BFS(graph begin) {
	int howToGo[10];
	int checked[10];
	int checkNum = 0, howToCount = 0;
	queue rem;
	rem.insert(&begin);
	graph* where = &begin;
#define result matrixOfCrossing[where->id-1][where->crossings[i]-1]
	while (howToCount != 10) {
		for (int i = 0; i < 3 && where->crossings[i] != 0; i++) {
			bool check = false;
			for (int d = 0; d < checkNum && !check; d++)
				check = checked[d] == result->id;
			for (int d = 0; d < rem.position && !check; d++)
				check = rem.arr[d]->id == result->id;
			if (!check) {
				rem.insert(result);
			}
		}
		howToGo[howToCount++] = rem.arr[0]->id;
		checked[checkNum++] = rem.arr[0]->id;
		where = rem.arr[0];
		rem.remove();
	}
	cout << "Обход в ширину:\n";
	for (int i = 0; i < howToCount; i++) {
		cout << howToGo[i] << ' ';
	}
}
void DFS(graph begin) {
	int howToGo[10];
	int checked[10];
	int checkNum = 0, howToCount = 0;
	stack rem;
	graph* where = &begin;
	while (howToCount != 10) {
		for (int i = 0; i < 3 && where->crossings[i] != 0; i++) {
			bool check = false;
			for (int d = 0; d < checkNum && !check; d++)
				check = checked[d] == result->id;
			for (int d = 0; d < rem.High() && !check; d++)
				check = rem.arr[d]->id == result->id;
			if (!check) {
				rem.insert(result);
			}
		}
		howToGo[howToCount++] = where->id;
		checked[checkNum++] = where->id;
		where = rem.remove();
	}
	cout << endl;
	cout << "Обход в глубину:\n";
	for (int i = 0; i < howToCount; i++) {
		cout << howToGo[i] << ' ';
	}
}
#undef result
#endif

#if methodOfKeeping == 3
graph A(1), B(2), C(3), D(4), E(5), F(6), G(7), H(8), I(9), J(10);

struct temp {
	int out;
	graph* whereto;
	temp(graph* c, int i = 0) {
		out = i;
		whereto = c;
	}
};


temp list[] = {
	temp(&B, 1), temp(&E, 1),
	temp(&A, 2), temp(&G, 2), temp(&H, 2),
	temp(&H, 3),
	temp(&F, 4), temp(&I, 4),
	temp(&A, 5), temp(&F, 5),
	temp(&D, 6), temp(&E, 6), temp(&I, 6),
	temp(&B, 7), temp(&H, 7),
	temp(&B, 8), temp(&C, 8),
	temp(&D, 9), temp(&F, 9), temp(&J, 9),
	temp(&I, 10)
};
void BFS(graph begin) {
	int howToGo[10];
	int checked[10];
	int checkNum = 0, howToCount = 0;
	queue rem;
	rem.insert(&begin);
	graph where = begin;
	while (howToCount != 10) {
		int from = 0;
		for (; where.id != list[from].out; from++);
		for (int i = 0; i < 3 && list[from + i].out == where.id && from + i != 21; i++) {
			bool check = false;
			for (int d = 0; d < checkNum && !check; d++)
				check = checked[d] == list[from + i].whereto->id;
			for (int d = 0; d < rem.position && !check; d++)
				check = rem.arr[d]->id == list[from + i].whereto->id;
			if (!check) {
				rem.insert(list[from + i].whereto);
			}
		}
		howToGo[howToCount++] = rem.arr[0]->id;
		checked[checkNum++] = rem.arr[0]->id;
		where = *rem.arr[0];
		rem.remove();
	}
	cout << "Обход в ширину:\n";
	for (int i = 0; i < howToCount; i++) {
		cout << howToGo[i] << ' ';
	}
}
void DFS(graph begin) {
	int howToGo[10];
	int checked[10];
	int checkNum = 0, howToCount = 0;
	stack rem;
	graph where = begin;
	while (howToCount != 10) {
		int from = 0;
		for (; where.id != list[from].out; from++);
			for (int i = 0; i < 3 && list[from + i].out == where.id && from + i != 21; i++) {
				bool check = false;
				for (int d = 0; d < checkNum && !check; d++)
					check = checked[d] == list[from + i].whereto->id;
				for (int d = 0; d < rem.High() && !check; d++)
					check = rem.arr[d]->id == list[from + i].whereto->id;
				if (!check) {
					rem.insert(list[from + i].whereto);
				}
			}
		howToGo[howToCount++] = where.id;
		checked[checkNum++] = where.id;
		where = *rem.remove();
	}
	cout << endl;
	cout << "Обход в глубину:\n";
	for (int i = 0; i < howToCount; i++) {
		cout << howToGo[i] << ' ';
	}
}

#endif

int main() {
	setlocale(LC_ALL, "ru");
#if methodOfKeeping == 1
	graph A(1), B(2), C(3), D(4), E(5), F(6), G(7), H(8), I(9), J(10);
	A.connectTo(&B, &E);
	B.connectTo(&A, &G, &H);
	C.connectTo(&H);
	D.connectTo(&F, &I);
	E.connectTo(&A, &F);
	F.connectTo(&D, &E, &I);
	G.connectTo(&B, &H);
	H.connectTo(&B, &C);
	I.connectTo(&D, &F, &J);
	J.connectTo(&I);
#endif
	cout << "Введите вершину, из которой хотите начать\n";
	int i;
	graph* k;
	cin >> i;
	switch (i) {
	case 1: k = &A;
		break;
	case 2: k = &B;
		break;
	case 3: k = &C;
		break;
	case 4: k = &D;
		break; 
	case 5: k = &E;
		break;
	case 6: k = &F;
		break;
	case 7: k = &G;
		break;
	case 8: k = &H;
		break;
	case 9: k = &I;
		break;
	case 10: k = &J;
		break;
	default: cout << "Несуществующая вершина";
		exit(0);
	}
	BFS(*k);
	DFS(*k);
}