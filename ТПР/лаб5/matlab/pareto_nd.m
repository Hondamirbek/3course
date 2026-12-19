function ip = pareto_nd(f1, f2)
    n = numel(f1);
    f1 = f1(:); f2 = f2(:);
    ip = true(n,1);
    for i = 1:n
        dom = (f1 <= f1(i)) & (f2 <= f2(i)) & ...
              ((f1 < f1(i)) | (f2 < f2(i)));
        dom(i) = false;
        if any(dom)
            ip(i) = false;
        end
    end
end
