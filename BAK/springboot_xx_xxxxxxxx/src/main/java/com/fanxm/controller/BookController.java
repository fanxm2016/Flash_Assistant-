package com.fanxm.controller;

import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/book")
public class BookController {
    @GetMapping
    public String getById(){
        System.out.println("Springboot is running fanxm test 04");
        return "Springboot is running fanxm 04";
    }
}
