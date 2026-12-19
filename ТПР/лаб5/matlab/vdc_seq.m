function q = vdc_seq(N, base)
    q = zeros(N,1);
    for i = 1:N
        x = 0;  b = 1/base;  n = i;
        while n > 0
            x = x + mod(n,base)*b;
            b = b/base;
            n = floor(n/base);
        end
        q(i) = x;
    end
end
