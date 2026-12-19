
function dxdt = sys1(t, x)
    dxdt = [x(2); (-450 * t * x(2)) / (225 * t^2 - 1)];
end

