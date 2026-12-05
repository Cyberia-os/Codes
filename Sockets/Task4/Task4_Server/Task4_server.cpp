#define _WINSOCK_DEPRECATED_NO_WARNINGS
#define _CRT_SECURE_NO_WARNINGS

#include <iostream>
#include <winsock2.h>
#include <ctime>
#include <string>
#include <clocale>

#pragma comment(lib, "ws2_32.lib")

using namespace std;

const int PORT = 12345;

string formatTime(const char* fmt) {
    time_t now = time(nullptr);
    tm ltm;
    localtime_s(&ltm, &now);

    char buf[64] = { 0 };
    strftime(buf, sizeof(buf), fmt, &ltm);
    return string(buf);
}

bool setNonBlocking(SOCKET s) {
    u_long mode = 1;
    return ioctlsocket(s, FIONBIO, &mode) == 0;
}

int waitReady(SOCKET s, bool forRead, bool forWrite, int timeoutMs = 10000) {
    fd_set rf, wf;
    FD_ZERO(&rf);
    FD_ZERO(&wf);

    if (forRead)  FD_SET(s, &rf);
    if (forWrite) FD_SET(s, &wf);

    timeval tv;
    tv.tv_sec = timeoutMs / 1000;
    tv.tv_usec = (timeoutMs % 1000) * 1000;

    return select(0, forRead ? &rf : nullptr, forWrite ? &wf : nullptr, nullptr, &tv);
}

SOCKET acceptAsync(SOCKET serverSocket, sockaddr_in* clientAddr, int* clientSize, int timeoutMs = 30000) {
    for (;;) {
        int r = waitReady(serverSocket, true, false, timeoutMs);
        if (r <= 0) return INVALID_SOCKET;

        SOCKET client = accept(serverSocket, (sockaddr*)clientAddr, clientSize);
        if (client != INVALID_SOCKET) return client;

        if (WSAGetLastError() != WSAEWOULDBLOCK) return INVALID_SOCKET;
    }
}

string recvSomeAsync(SOCKET s, int timeoutMs = 10000) {
    for (;;) {
        int r = waitReady(s, true, false, timeoutMs);
        if (r <= 0) return "";

        char buf[256] = { 0 };
        int n = recv(s, buf, sizeof(buf) - 1, 0);

        if (n > 0) return string(buf, n);
        if (n == 0) return "";

        if (WSAGetLastError() != WSAEWOULDBLOCK) return "";
    }
}

bool sendAllAsync(SOCKET s, const string& data, int timeoutMs = 10000) {
    size_t sent = 0;

    while (sent < data.size()) {
        int r = waitReady(s, false, true, timeoutMs);
        if (r <= 0) return false;

        int n = send(s, data.data() + sent, (int)(data.size() - sent), 0);
        if (n == SOCKET_ERROR) {
            if (WSAGetLastError() == WSAEWOULDBLOCK) continue;
            return false;
        }

        if (n == 0) return false;
        sent += n;
    }
    return true;
}

int main() {
    setlocale(LC_ALL, "Russian");

    WSADATA wsaData;
    if (WSAStartup(MAKEWORD(2, 2), &wsaData) != 0) {
        cerr << "WSAStartup failed" << endl;
        return 1;
    }

    SOCKET serverSocket = socket(AF_INET, SOCK_STREAM, 0);
    if (serverSocket == INVALID_SOCKET) {
        cerr << "socket failed" << endl;
        WSACleanup();
        return 1;
    }

    sockaddr_in serverAddr{};
    serverAddr.sin_family = AF_INET;
    serverAddr.sin_addr.s_addr = INADDR_ANY;
    serverAddr.sin_port = htons(PORT);

    if (bind(serverSocket, (sockaddr*)&serverAddr, sizeof(serverAddr)) == SOCKET_ERROR) {
        cerr << "bind failed" << endl;
        closesocket(serverSocket);
        WSACleanup();
        return 1;
    }

    if (listen(serverSocket, SOMAXCONN) == SOCKET_ERROR) {
        cerr << "listen failed" << endl;
        closesocket(serverSocket);
        WSACleanup();
        return 1;
    }

    setNonBlocking(serverSocket);

    cout << "Асинхронный сервер времени/даты запущен и ждет клиента..." << endl;

    sockaddr_in clientAddr{};
    int clientSize = sizeof(clientAddr);

    SOCKET clientSocket = acceptAsync(serverSocket, &clientAddr, &clientSize);
    if (clientSocket == INVALID_SOCKET) {
        cerr << "accept failed" << endl;
        closesocket(serverSocket);
        WSACleanup();
        return 1;
    }

    setNonBlocking(clientSocket);

    string request = recvSomeAsync(clientSocket);
    string response;

    if (request == "1") {
        response = formatTime("%H:%M:%S");
    }
    else if (request == "2") {
        response = formatTime("%d.%m.%Y");
    }
    else {
        response = "Неверный запрос";
    }

    sendAllAsync(clientSocket, response);

    cout << "Ответ отправлен (" << response << "). Разрыв соединения." << endl;

    closesocket(clientSocket);
    closesocket(serverSocket);
    WSACleanup();

    system("pause");
    return 0;
}