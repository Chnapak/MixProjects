




def uncomb(C, K):
    shift = K & 0b111  # same shift amount as before
    x = ~C & 0xFF           # invert
    x = rotate_right(x, shift)
    x = ~x & 0xFF
    x = rotate_left(x, shift)
    P = x ^ K               # finally XOR with K
    return P

def rotate_left(val, r):
    return ((val << r) & 0xFF) | (val >> (8 - r))

def rotate_right(val, r):
    return ((val >> r) | (val << (8 - r))) & 0xFF
