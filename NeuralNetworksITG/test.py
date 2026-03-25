
a = 0.55
N = 1000


def taylor_ln(x, n):
    result = -0.597837000756
    for k in range(1, n+1):
        result += ((-1)**(k-1)) * ((x-a)**k) / (k * a**k)
    return result

print(taylor_ln(0.5, 100))