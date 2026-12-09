#define WIN32_LEAN_AND_MEAN
#include <iostream>
#include <string>
#include <winsock2.h>
#include <ws2tcpip.h>

#pragma comment(lib, "ws2_32.lib")

using namespace std;

int main() {
    setlocale(LC_ALL, "RU"); 
    WSADATA wsaData;
    if (WSAStartup(MAKEWORD(2, 2), &wsaData) != 0) {
        cerr << "WSAStartup failed\n";
        return 1;
    }

    const char* host = "example.com";
    const char* port = "80";

    addrinfo hints{};
    hints.ai_family = AF_UNSPEC;
    hints.ai_socktype = SOCK_STREAM;

    addrinfo* res = nullptr;
    if (getaddrinfo(host, port, &hints, &res) != 0) {
        cerr << "getaddrinfo failed\n";
        WSACleanup();
        return 1;
    }

    SOCKET sock = socket(res->ai_family, res->ai_socktype, res->ai_protocol);
    if (sock == INVALID_SOCKET) {
        cerr << "socket failed\n";
        freeaddrinfo(res);
        WSACleanup();
        return 1;
    }

    if (connect(sock, res->ai_addr, static_cast<int>(res->ai_addrlen)) == SOCKET_ERROR) {
        cerr << "connect failed\n";
        closesocket(sock);
        freeaddrinfo(res);
        WSACleanup();
        return 1;
    }
    freeaddrinfo(res);

    string request =
        "GET / HTTP/1.1\r\n"
        "Host: example.com\r\n"
        "Connection: close\r\n"
        "\r\n";

    send(sock, request.c_str(), static_cast<int>(request.size()), 0);

    string response;
    char buf[4096];
    int n;

    while ((n = recv(sock, buf, sizeof(buf), 0)) > 0) {
        response.append(buf, n);
    }

    closesocket(sock);
    WSACleanup();

    size_t header_end = response.find("\r\n\r\n");
    if (header_end == string::npos) {
        cerr << "Некорректный HTTP-ответ\n";
        return 1;
    }

    string head_block = response.substr(0, header_end);
    string body = response.substr(header_end + 4);

    size_t status_end = head_block.find("\r\n");
    string status_line = (status_end != string::npos) ? head_block.substr(0, status_end) : head_block;
    string headers = (status_end != string::npos) ? head_block.substr(status_end + 2) : "";

    cout << "Статус-строка:\n" << status_line << "\n\n";
    cout << "Заголовки:\n" << headers << "\n\n";
    cout << "Тело ответа:\n" << body << "\n";

    return 0;
}
