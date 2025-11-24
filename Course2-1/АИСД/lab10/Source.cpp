#include <iostream>
#include <vector>
#include <cstdlib>
#include <iomanip>
#include <ctime>
#include <limits.h>

using namespace std;

const int NUM_ANTS = 10;  
int NUM_ITERATIONS = 100;
float ALPHA = 1.0;
float BETA = 2.0;
const float RHO = 0.65;
const float Q = 100.0;


struct Graph {
    int numVertices;
    vector<vector<int>> distances;
    vector<vector<float>> pheromones;

    Graph(int n) : numVertices(n) {
        distances.resize(n, vector<int>(n, 0));
        pheromones.resize(n, vector<float>(n, 1.0));
    }

    void addEdge(int u, int v, int dist) {
        distances[u][v] = dist;
        distances[v][u] = dist;
    }
};
int selectNextCity(const Graph& graph, vector<bool>& visited, int currentCity) {
    float total = 0.0;
    vector<float> probabilities(graph.numVertices, 0.0);

    for (int i = 0; i < graph.numVertices; ++i) {
        if (!visited[i] && graph.distances[currentCity][i] > 0) {
            probabilities[i] = pow(graph.pheromones[currentCity][i], ALPHA) *
                pow(1.0 / graph.distances[currentCity][i], BETA);
            total += probabilities[i];
        }
    }

    for (int i = 0; i < graph.numVertices; ++i) {
        probabilities[i] /= total;
    }

    float randValue = static_cast<float>(rand()) / RAND_MAX;
    float cumulativeProbability = 0.0;

    for (int i = 0; i < graph.numVertices; ++i) {
        if (!visited[i] && graph.distances[currentCity][i] > 0) {
            cumulativeProbability += probabilities[i];
            if (cumulativeProbability >= randValue) {
                return i;
            }
        }
    }
    return -1;
}
void updatePheromones(Graph& graph, const vector<vector<int>>& allPaths, const vector<int>& pathLengths) {
    for (int i = 0; i < graph.numVertices; ++i) {
        for (int j = 0; j < graph.numVertices; ++j) {
            graph.pheromones[i][j] *= (1 - RHO);
        }
    }

    for (size_t i = 0; i < allPaths.size(); ++i) {
        int pathLength = pathLengths[i];
        for (size_t j = 0; j < allPaths[i].size() - 1; ++j) {
            int u = allPaths[i][j];
            int v = allPaths[i][j + 1];
            graph.pheromones[u][v] += Q / pathLength;
            graph.pheromones[v][u] += Q / pathLength;
        }
    }
}
int main() {
    setlocale(LC_ALL, "ru");
    srand(time(0));
    cout << "введите количество городов: ";
    int N; cin >> N;
    Graph graph(N);
    cout << "расстояния между городами:\n";
    for (int i = 0; i < N; i++)
    {
        for (int j = 0; j < N; j++)
        {
            if (i != j)
            {
                int d = (int)(10 * rand() / RAND_MAX + 1);
                graph.addEdge(i, j, d);
            }
            else
            {
                graph.addEdge(i, j, INT_MAX);
            }
        }
    }
    for (int i = 0; i < N; i++)
    {
        for (int j = 0; j < N; j++)
        {
            if (i != j) {
                cout << setw(2) << graph.distances[i][j] << ' ';
            }
            else
            {
                cout << "- ";
            }
        }
        cout << '\n';
    }
    //1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1 1
    cout << "ввод начальных значений феромонов:\n";
    for (int i = 0; i < N; i++)
    {
        for (int j = 0; j < N; j++)
        {

            if (j > i)
            {
                cout << "из " << i + 1 << " в " << j + 1 << ": ";
                float f; cin >> f;
                graph.pheromones[i][j] = f;
                graph.pheromones[j][i] = f;
            }
        }

    }
    cout << "альфа: ";
    cin >> ALPHA;
    cout << "бета: ";
    cin >> BETA;
    cout << " количество итераций: ";
    cin >> NUM_ITERATIONS;
    for (int iter = 0; iter < NUM_ITERATIONS; ++iter) {
        vector<vector<int>> allPaths(NUM_ANTS);
        vector<int> pathLengths(NUM_ANTS, 0);
        cout << "итерация " << iter + 1 << ":\n";
        for (int ant = 0; ant < NUM_ANTS; ++ant) {
            vector<bool> visited(graph.numVertices, false);
            vector<int> path;
            int currentCity = 0;
            visited[currentCity] = true;
            path.push_back(currentCity);

            while (path.size() < graph.numVertices) {
                int nextCity = selectNextCity(graph, visited, currentCity);
                visited[nextCity] = true;
                path.push_back(nextCity);
                currentCity = nextCity;
            }

            allPaths[ant] = path;
            int pathLength = 0;
            for (size_t i = 0; i < path.size() - 1; ++i) {
                pathLength += graph.distances[path[i]][path[i + 1]];
            }
            pathLengths[ant] = pathLength;
        }
        updatePheromones(graph, allPaths, pathLengths);
        int minpath = pathLengths[0];
        int minidx = 0;
        for (int i = 0; i < pathLengths.size(); i++)
        {
            if (pathLengths[i] < minpath)
            {
                minpath = pathLengths[i];
                minidx = i;
            }
        }
        cout << "лучший маршрут: \n";
        for (int i = 0; i < allPaths[minidx].size(); i++)
        {
            cout << allPaths[minidx][i] + 1 << ' ';
        }
        cout << "\nрасстояние: " << minpath << '\n';
        cout << "все маршруты: \n";
        for (int i = 0; i < allPaths.size(); i++)
        {
            for (int j = 0; j < allPaths[i].size(); j++)
            {
                cout << allPaths[i][j] + 1 << ' ';
            }

            cout << " расстояние:" << pathLengths[i] << '\n';
        }
    }
    return 0;
}