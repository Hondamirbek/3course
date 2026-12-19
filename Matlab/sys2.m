function dxdt = sys2(t, x)
    dxdt = [x(2); x(3); exp(-t) - 3*x(3) - 3*x(2) - x(1)];
end
